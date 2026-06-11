<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CorpGoodsInfo.aspx.cs" Inherits="GoodsInfo_CorpGoodsInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center" valign="middle" height="60">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td width="100" align="right">药品名称：</td>
                                <td width="200" align="left">
                                    
                                    <asp:TextBox ID="txt_goodsName" runat="server" CssClass="text"></asp:TextBox></td>
                                <td align="center" width="100">
                                    <asp:Button ID="btnselect"  runat="server" Text="查 询" Width="60" CssClass="bluebutton" OnClick="pagebar_PageClick" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView" DataKeyNames="GOODSID">
                            <Columns>
                                <asp:TemplateField HeaderText="省采药品编码" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="130">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr><td><%#Eval("GOODSID") %></td><td style="color:red">|</td><td><%#Eval("GOODSCODE") %></td></tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="130px" />
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="datakey" HeaderText="省采药品编码" />--%>
                                <asp:BoundField DataField="GOODSNAME" HeaderText="药品名称" />
                                <asp:BoundField DataField="SPEC" HeaderText="规格" />
                                <asp:BoundField DataField="PRODUCERNAME" HeaderText="生产厂家" />
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商" />
                                <asp:BoundField DataField="USEUNIT" HeaderText="单位" />
                                <asp:BoundField DataField="SELLPRICE" HeaderText="单价" DataFormatString="{0:0.##}" />
                                <asp:BoundField DataField="ITEMNAME" HeaderText="项目"  />
                                <asp:BoundField DataField="lastUpdateTime" HeaderText="更新时间"   />
                                <asp:TemplateField HeaderText="客户药品编码" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="Hid_datakey" runat="server" Value='<%#Eval("GOODSID") %>' />
                                        <asp:TextBox ID="txt_Corpgoodsid" runat="server" CssClass="text" Width="100" Text='<%#Eval("HISGOODSID") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="药品产地编码" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_CorpProgoodsid" runat="server" CssClass="text" Width="100" Text='<%#Eval("HISPROID") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="转换比" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_Ratio" runat="server" CssClass="text" Width="50" Text='<%#Eval("RATIO") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="60px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="编辑" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="100">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="center" width="50%">
                                                    <asp:Button ID="btnedit" runat="server" CssClass="btnedit" OnCommand="btnedit_Command" CommandArgument='<%# Container.DataItemIndex %>' />&nbsp;
                                                    <asp:Button ID="btndelete" OnClientClick="javascript:return confirm('确定删除吗?')" runat="server" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btndelete" OnCommand="btndelete_Command" />
                                                </td
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <div align="right">
                            <cc2:PageBar ID="pagebar" runat="server" PageSize="15" OnPageClick="pagebar_PageClick" />
                        </div>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

