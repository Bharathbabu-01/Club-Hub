using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;

namespace Club
{
    /// <summary>
    /// WCF service (Siddhant). Wraps ASU's public Google Calendar iCal feed
    /// (linked from registrar.asu.edu/academic-calendar) so club officers can avoid scheduling
    /// events on major academic blackouts (breaks, holidays).
    /// </summary>
    [ServiceContract(Namespace = "http://club.cse445/services/calendar")]
    public interface IAsuAcademicCalendarService
    {
        /// <summary>Returns the next N calendar entries (date + title) from the feed.</summary>
        [OperationContract]
        string[] NextAcademicHighlights(int maxItems);
    }

    [ServiceBehavior(IncludeExceptionDetailInFaults = false)]
    public class AsuAcademicCalendarService : IAsuAcademicCalendarService
    {
        /// <summary>Public iCal URL referenced on the registrar academic calendar page.</summary>
        public const string AsuCalendarIcalUrl =
            "https://calendar.google.com/calendar/ical/asu.edu_q065bkoducouhbr42c83548dgk%40group.calendar.google.com/public/basic.ics";

        private const string UserAgent = "CSE445-ClubHub/1.0 (university-course-project)";

        public string[] NextAcademicHighlights(int maxItems)
        {
            if (maxItems < 1) maxItems = 8;
            if (maxItems > 50) maxItems = 50;

            try
            {
                string ical = HttpGetIcal(AsuCalendarIcalUrl);
                var events = ParseIcsEvents(ical);
                var today = DateTime.UtcNow.Date;

                var upcoming = events
                    .Where(e => e.Start.Date >= today.AddDays(-1))
                    .OrderBy(e => e.Start)
                    .Take(maxItems)
                    .Select(e => e.Start.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) + ": " + e.Summary)
                    .ToArray();

                if (upcoming.Length == 0)
                    return new[] { "No upcoming events parsed from calendar feed.", "Source: " + AsuCalendarIcalUrl };

                var header = new List<string>
                {
                    "ASU academic calendar (next " + upcoming.Length + " from public iCal feed)",
                    "Use this to plan club events around breaks and university closures."
                };
                header.AddRange(upcoming);
                header.Add("Source: registrar-linked Google Calendar iCal");
                return header.ToArray();
            }
            catch (WebException ex)
            {
                return new[] { "Could not download ASU calendar feed: " + ex.Message };
            }
            catch (Exception ex)
            {
                return new[] { "Error reading calendar: " + ex.Message };
            }
        }

        private static string HttpGetIcal(string url)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = UserAgent;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream()))
                return sr.ReadToEnd();
        }

        private struct IcsEvent
        {
            public DateTime Start;
            public string Summary;
        }

        private static List<IcsEvent> ParseIcsEvents(string ical)
        {
            var list = new List<IcsEvent>();
            var lines = UnfoldIcsLines(ical);
            string summary = null;
            DateTime? dtStart = null;
            bool inEvent = false;

            foreach (string raw in lines)
            {
                string line = raw.TrimEnd('\r', '\n');
                if (line == "BEGIN:VEVENT")
                {
                    inEvent = true;
                    summary = null;
                    dtStart = null;
                }
                else if (line == "END:VEVENT" && inEvent)
                {
                    inEvent = false;
                    if (dtStart.HasValue && !string.IsNullOrWhiteSpace(summary))
                        list.Add(new IcsEvent { Start = dtStart.Value, Summary = CleanSummary(summary) });
                }
                else if (inEvent)
                {
                    if (line.StartsWith("SUMMARY", StringComparison.OrdinalIgnoreCase))
                    {
                        int sc = line.IndexOf(':');
                        if (sc >= 0) summary = UnfoldValue(line.Substring(sc + 1));
                    }
                    else if (line.StartsWith("DTSTART", StringComparison.OrdinalIgnoreCase))
                        dtStart = ParseDtStart(line);
                }
            }

            return list;
        }

        private static List<string> UnfoldIcsLines(string ical)
        {
            var rawLines = ical.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var result = new List<string>();
            var sb = new StringBuilder();

            foreach (string l in rawLines)
            {
                if (l.Length == 0)
                {
                    if (sb.Length > 0) { result.Add(sb.ToString()); sb.Clear(); }
                    continue;
                }
                if (l[0] == ' ' || l[0] == '\t')
                    sb.Append(l.Substring(1));
                else
                {
                    if (sb.Length > 0) result.Add(sb.ToString());
                    sb.Clear();
                    sb.Append(l);
                }
            }
            if (sb.Length > 0) result.Add(sb.ToString());
            return result;
        }

        private static string UnfoldValue(string v)
        {
            return v.Replace("\\n", " ").Replace("\\,", ",").Trim();
        }

        private static string CleanSummary(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            int idx = s.IndexOf("http", StringComparison.OrdinalIgnoreCase);
            if (idx > 0) s = s.Substring(0, idx).Trim();
            return s;
        }

        private static DateTime? ParseDtStart(string line)
        {
            int lastColon = line.LastIndexOf(':');
            if (lastColon < 0) return null;
            string value = line.Substring(lastColon + 1).Trim();
            if (value.Length < 8) return null;

            bool dateOnly = line.IndexOf("VALUE=DATE", StringComparison.OrdinalIgnoreCase) >= 0;

            if (dateOnly || (value.Length == 8 && value.All(char.IsDigit)))
            {
                string d8 = value.Substring(0, 8);
                if (DateTime.TryParseExact(d8, "yyyyMMdd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime day))
                    return DateTime.SpecifyKind(day, DateTimeKind.Utc);
            }

            if (value.EndsWith("Z", StringComparison.Ordinal))
            {
                if (DateTime.TryParseExact(value, "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime z))
                    return z;
            }

            if (value.Length >= 15 && value[8] == 'T')
            {
                string withZ = value.Length == 16 && value[15] == 'Z' ? value : value.Substring(0, 15) + "Z";
                if (DateTime.TryParseExact(withZ, "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime z2))
                    return z2;
            }

            return null;
        }
    }
}
