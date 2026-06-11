<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" Theme="Blue" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>医药在线登录</title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="height:120px"></div>
    <div align="center">
        <table border="0" cellpadding="0" cellspacing="0" width="50%" class="logintable">
            <tr>
                <td width="40%" class="loginback" align="center" valign="top">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center" valign="middle" height="160">
                                <img src="App_Themes/Blue/Images/logo.png" width="160" height="160" />
                            </td>
                        </tr>
                        <tr>
                            <td align="center" valign="middle" height="240">
                                <p class="titlefont">
                                    <br />
                                    <br />
                                    医院药事信息服务管理系统</p>
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="60%">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td colspan="2" align="center" height="80" valign="middle">
                                <p class="fontlogin">
                                    用户登录</p>
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="right" height="80" valign="middle">
                                <p class="fontloginname">
                                    用户名</p>
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Name" runat="server" CssClass="txt_name"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="right" height="80" valign="middle">
                                <p class="fontloginname">
                                    密 码</p>
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_pwd" runat="server" TextMode="Password" CssClass="txt_name"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="right" height="80" valign="middle">
                                <p class="fontloginname">
                                    验证码</p>
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_yz" runat="server" CssClass="txt_yz"></asp:TextBox>&nbsp;<asp:ImageButton
                                    ID="imgcheck" runat="server" Width="60" Height="20" ImageUrl="~/Confirmation.aspx" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center" height="80" valign="middle">
                                <asp:Button ID="btnlogin" runat="server" Text="登录" CssClass="btnlogin" OnClick="btnlogin_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            </table>
    </div>
    </form>
</body>
</html>
<script type="text/javascript">
    document.addEventListener("DOMContentLoaded", function () {
        var inputs = [
            document.getElementById("<%= txt_Name.ClientID %>"),
            document.getElementById("<%= txt_pwd.ClientID %>"),
            document.getElementById("<%= txt_yz.ClientID %>")
        ];
        var loginBtn = document.getElementById("<%= btnlogin.ClientID %>");

        inputs.forEach(function(input) {
            if (input) {
                input.addEventListener("keydown", function (event) {
                    if (event.key === "Enter") {
                        event.preventDefault();
                        loginBtn.click();
                    }
                });
            }
        });
    });
</script>