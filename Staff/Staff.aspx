<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Staff.aspx.cs" Inherits="Club.Staff" %>

<!DOCTYPE html>
<html>
<head>
    <title>Staff Page - Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Staff Page</h1>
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

        <h2>Create New Club</h2>
        <p>Staff can create clubs for members to join.</p>

        Club Name:
        <asp:TextBox ID="txtClubName" runat="server" Width="250px"></asp:TextBox>
        <br /><br />

        Description:
        <asp:TextBox ID="txtDescription" runat="server" Width="400px"
            TextMode="MultiLine" Rows="3"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnCreateClub" runat="server"
            Text="Create Club"
            OnClick="btnCreateClub_Click" />

        <br /><br />

        <asp:Label ID="lblClubMessage" runat="server"></asp:Label>

        <hr />

        <h2>Existing Clubs</h2>
        <p>All clubs created so far. Click Delete to remove a club.</p>

        <asp:Panel ID="pnlNoClubs" runat="server" Visible="false">
            <i>No clubs yet. Create one above.</i>
        </asp:Panel>

        <asp:Repeater ID="rptClubs" runat="server" OnItemCommand="rptClubs_ItemCommand">
            <HeaderTemplate>
                <table border="1" cellpadding="8" cellspacing="0">
                    <tr style="background-color: #dce8ff;">
                        <th>Club Name</th>
                        <th>Description</th>
                        <th>Created By</th>
                        <th>Created On</th>
                        <th>Members</th>
                        <th>Action</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("CreatedBy") %></td>
                    <td><%# Eval("CreatedDate") %></td>
                    <td><%# Eval("MemberCount") %></td>
                    <td>
                        <asp:Button runat="server"
                            CommandName="Delete"
                            CommandArgument='<%# Eval("ClubId") %>'
                            Text="Delete"
                            OnClientClick="return confirm('Delete this club? All member join records and events for this club will be lost.');" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>

        <hr />

        <h2>Create New Event</h2>
        <p>Events belong to a specific club. Only members of that club will see the event.</p>

        For Club:
        <asp:DropDownList ID="ddlClubForEvent" runat="server"></asp:DropDownList>
        <br /><br />

        Event Name:
        <asp:TextBox ID="txtEventName" runat="server" Width="250px"></asp:TextBox>
        <br /><br />

        Event Date:
        <asp:TextBox ID="txtEventDate" runat="server" Width="150px" TextMode="Date"></asp:TextBox>
        <br /><br />

        Description:
        <asp:TextBox ID="txtEventDescription" runat="server" Width="400px"
            TextMode="MultiLine" Rows="3"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnCreateEvent" runat="server"
            Text="Create Event"
            OnClick="btnCreateEvent_Click" />

        <br /><br />

        <asp:Label ID="lblEventMessage" runat="server"></asp:Label>

        <hr />

        <h2>Existing Events</h2>
        <p>All events across all clubs.</p>

        <asp:Panel ID="pnlNoEvents" runat="server" Visible="false">
            <i>No events yet. Create one above.</i>
        </asp:Panel>

        <asp:Repeater ID="rptEvents" runat="server" OnItemCommand="rptEvents_ItemCommand">
            <HeaderTemplate>
                <table border="1" cellpadding="8" cellspacing="0">
                    <tr style="background-color: #dce8ff;">
                        <th>Event Name</th>
                        <th>Club</th>
                        <th>Date</th>
                        <th>Description</th>
                        <th>Created By</th>
                        <th>Attendees</th>
                        <th>Action</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td><%# Eval("ClubName") %></td>
                    <td><%# Eval("EventDate") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("CreatedBy") %></td>
                    <td><%# Eval("AttendeeCount") %></td>
                    <td>
                        <asp:Button runat="server"
                            CommandName="DeleteEvent"
                            CommandArgument='<%# Eval("EventId") %>'
                            Text="Delete"
                            OnClientClick="return confirm('Delete this event?');" />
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