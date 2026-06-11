<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PassWord.aspx.cs" Inherits="PassWord" Title="密码修改" Theme="Blue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="left" height="30" style="border: solid 1px #cccccc; padding-left: 10px">
                        密码修改
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" style="padding-top: 10px">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td align="right" valign="middle" height="30">
                                    旧密码：
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtoldpass" TextMode="Password" runat="server" CssClass="text" Width="200"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="middle" height="30">
                                    新密码：
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txtnewpass" TextMode="Password" runat="server" CssClass="text" Width="200"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" width="20%">
                                    密码强度：
                                </td>
                                <td align="left">
                                    <table width="166" height="20" border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td id="iWeak" align="center" bgcolor="#C9E0DA">
                                                <font color="#FFFFFF">弱</font>
                                            </td>
                                            <td id="iMedium" align="center" bgcolor="#C9E0DA">
                                                <font color="#FFFFFF">中</font>
                                            </td>
                                            <td id="iStrong" align="center" bgcolor="#C9E0DA">
                                                <font color="#FFFFFF">强</font>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="middle" height="30">
                                    密码验证：
                                </td>
                                <td align="left">
                                    <asp:TextBox ID="txt_yz" TextMode="Password" runat="server" CssClass="text" Width="200"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" height="50" align="center" valign="middle">
                                    <asp:Button ID="btnok" runat="server" Text="保存" CssClass="bluebutton" Width="50" OnClick="btnok_Click"/>
                                </td>
                            </tr>
                            <%--<tr>
                            <td colspan="2"><asp:TextBox ID="txt_ys" runat="server"></asp:TextBox></td>
                            </tr>--%>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

