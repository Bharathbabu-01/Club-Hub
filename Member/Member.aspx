<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Member.aspx.cs" Inherits="Club.Member" %>

<!DOCTYPE html>
<html>
<head>
    <title>Member Page - Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Member Page</h1>
        <asp:Label ID="lblWelcome" runat="server" Font-Bold="true"></asp:Label>

        <br /><br />

        <asp:Button ID="btnChangePassword" runat="server"
            Text="Change Password"
            OnClick="btnChangePassword_Click" />
        &nbsp;
        <asp:Button ID="btnLogout" runat="server"
            Text="Logout"
            OnClick="btnLogout_Click" />
        &nbsp;
        <asp:Button ID="btnHome" runat="server"
            Text="Back to Home"
            OnClick="btnHome_Click" />

        <hr />

        <h2>Available Clubs</h2>
        <p>Browse clubs below. Click Join to become a member, or Leave if you are already a member.</p>

        <asp:Label ID="lblClubMessage" runat="server" ForeColor="Blue"></asp:Label>

        <br /><br />

        <asp:Panel ID="pnlNoClubs" runat="server" Visible="false">
            <i>No clubs have been created yet. Check back later.</i>
        </asp:Panel>

        <asp:Repeater ID="rptClubs" runat="server" OnItemCommand="rptClubs_ItemCommand">
            <HeaderTemplate>
                <table border="1" cellpadding="8" cellspacing="0">
                    <tr style="background-color: #dce8ff;">
                        <th>Club Name</th>
                        <th>Description</th>
                        <th>Created By</th>
                        <th>Members</th>
                        <th>Action</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("CreatedBy") %></td>
                    <td><%# Eval("MemberCount") %></td>
                    <td>
                        <asp:Button runat="server"
                            CommandName='<%# Eval("Action") %>'
                            CommandArgument='<%# Eval("ClubId") %>'
                            Text='<%# Eval("Action") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>

        <hr />

        <h2>My Club Events</h2>
        <p>Events for clubs you have joined. Click Attend to RSVP yes, or Cancel to RSVP no.</p>

        <asp:Label ID="lblEventMessage" runat="server" ForeColor="Blue"></asp:Label>

        <br /><br />

        <asp:Panel ID="pnlNoEvents" runat="server" Visible="false">
            <i>No upcoming events. Either you have not joined any clubs, or your clubs have no events yet.</i>
        </asp:Panel>

        <asp:Repeater ID="rptEvents" runat="server" OnItemCommand="rptEvents_ItemCommand">
            <HeaderTemplate>
                <table border="1" cellpadding="8" cellspacing="0">
                    <tr style="background-color: #dce8ff;">
                        <th>Event Name</th>
                        <th>Club</th>
                        <th>Date</th>
                        <th>Description</th>
                        <th>Attending</th>
                        <th>Your RSVP</th>
                        <th>Action</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td><%# Eval("ClubName") %></td>
                    <td><%# Eval("EventDate") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("AttendeeCount") %></td>
                    <td><%# Eval("RsvpStatus") %></td>
                    <td>
                        <asp:Button runat="server"
                            CommandName='<%# Eval("Action") %>'
                            CommandArgument='<%# Eval("EventId") %>'
                            Text='<%# Eval("Action") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>

    </form>
</body>
</html>