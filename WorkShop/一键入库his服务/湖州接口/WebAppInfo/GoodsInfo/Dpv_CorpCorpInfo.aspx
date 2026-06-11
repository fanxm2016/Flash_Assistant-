<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Dpv_CorpCorpInfo.aspx.cs" Inherits="GoodsInfo_Dpv_CorpCorpInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center" valign="middle" height="60">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td width="100" align="right">单位名称：</td>
                                <td width="200" align="left">
                                    
                                    <asp:TextBox ID="txt_CorpName" runat="server" CssClass="text"></asp:TextBox></td>
                                <td align="center" width="100">
                                    <asp:Button ID="btnselect" runat="server" Text="查 询" Width="60" CssClass="bluebutton" OnClick="pagebar_PageClick" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView" DataKeyNames="CORPID" OnRowDataBound="MyGridView_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="CORPID" HeaderText="企业编码" />
                                <asp:BoundField DataField="CORPNAME" HeaderText="企业名称" />
                                <asp:TemplateField HeaderText="类型" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                     <asp:HiddenField ID="Hid_type" runat="server" Value='<%#Eval("TYPEID") %>' />
                                     <asp:DropDownList ID="ddl_type" runat="server">
                                         <asp:ListItem Value="0">无</asp:ListItem>
                                         <asp:ListItem Value="1">非集采</asp:ListItem>
                                          <asp:ListItem Value="2">集采</asp:ListItem>
                                     </asp:DropDownList>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HIS供应商编码" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="Hid_datakey" runat="server" Value='<%#Eval("CORPID") %>' />
                                        <asp:TextBox ID="txt_corpcode" runat="server" Text='<%#Eval("HISCORPID") %>' CssClass="text" Width="100"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="保存" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="70">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="center">
                                                    <asp:Button ID="btnedit" runat="server" CssClass="btnedit" OnCommand="btnedit_Command" CommandArgument='<%# Container.DataItemIndex %>' />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <div align="right">
                            <cc2:PageBar ID="pagebar" runat="server" PageSize="15" OnPageClick="pagebar_PageClick"  />
                        </div>
                    </td>
                </tr>
            </table>
            </ContentTemplate>
         </asp:UpdatePanel>
</asp:Content>

