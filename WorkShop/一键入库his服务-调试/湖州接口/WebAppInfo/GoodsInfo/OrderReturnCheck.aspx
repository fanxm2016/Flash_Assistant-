<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderReturnCheck.aspx.cs" Inherits="GoodsInfo_OrderReturnCheck" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:updatepanel id="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center" valign="top">
                        <asp:HiddenField ID="Hid" runat="server" />
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView">
                            <Columns>
                                <asp:BoundField DataField="ORDERNO" HeaderText="订单号" />
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <asp:BoundField DataField="ADDRESSNAME" HeaderText="送货地址" />
                               
                                <asp:TemplateField HeaderText="操作">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="center" valign="middle"><asp:Button ID="btnedit" OnClientClick="javascript:return confirm('确定收货吗?')" runat="server" CssClass="btnedit" OnCommand="btnedit_Command" CommandArgument='<%# Eval("ORDERNO") %>' /></td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:updatepanel>
</asp:Content>

