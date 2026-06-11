<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderGoodsInfo.aspx.cs" Inherits="GoodsInfo_OrderGoodsInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:updatepanel id="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td height="20">
                        <asp:Label ID="L_tt" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView">
                            <Columns>
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <asp:BoundField DataField="GOODSID" HeaderText="HIS药品编码" />
                                <asp:BoundField DataField="PROGOODSID" HeaderText="HIS产地编码" />
                                <asp:BoundField DataField="GOODSNAME" HeaderText="药品名称" />
                                <asp:BoundField DataField="SPEC" HeaderText="规格" />
                                <asp:BoundField DataField="PRODUCER" HeaderText="产地" />
                                <asp:BoundField DataField="ORDERAMOUNT" HeaderText="数量" />
                                <asp:TemplateField HeaderText="对码">
                                    <ItemTemplate>
                                        <a href='CorpGoodsInfo.aspx?goodsname=<%#Eval("SpellCode") %>'><%#Eval("GOODSNAME") %></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="删除">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="center" valign="middle"><asp:Button ID="btnedit" OnClientClick="javascript:return confirm('确定删除吗?')" runat="server" CssClass="btndelete" OnCommand="btnedit_Command" CommandArgument='<%# Eval("ORDERCODE") %>' /></td>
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

