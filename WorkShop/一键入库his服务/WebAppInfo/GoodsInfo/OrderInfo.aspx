<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderInfo.aspx.cs" Inherits="GoodsInfo_OrderInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center" valign="middle" height="100">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <%--<td align="right" width="80" height="30">采购时间：
                                </td>
                                <td>从
                                </td>
                                <td align="left">
                                    <input type="text" class="laydate-icon" runat="server" id="txt_sdate" onclick="laydate()" />
                                </td>
                                <td>至
                                </td>
                                <td align="left">
                                    <input type="text" class="laydate-icon" runat="server" id="txt_edate" onclick="laydate()" />
                                </td>--%>
                                <td align="right" width="80" height="30">供应商：
                                </td>
                                <td align="left">
                                    <asp:DropDownList ID="ddl_address" runat="server" Width="100"></asp:DropDownList>
                                </td>
                                <td width="120" align="center">
                                    <asp:Button ID="btnselect" runat="server" CssClass="orderbtnselect" OnClick="pagebar_PageClick" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView"  OnRowDataBound="MyGridView_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="ORDERNO" HeaderText="订单编号" />
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <%--<asp:BoundField DataField="ADDRESSNAME" HeaderText="站点" />--%>
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商" />
                                <asp:TemplateField HeaderText="查 看" ItemStyle-Width="80" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <a href="OrderInfoView.aspx?OrderNo=<%#Eval("ORDERNO") %>&AddressId=<%#Eval("ADDRESSID") %>&Provider=<%#Eval("Provider") %>" target="_blank">查 看</a>
                                        <%--<asp:Button ID="btnok" runat="server" CssClass="bluebutton" CommandArgument='<%# Eval("ORDERNO")%>' CommandName='<%#Eval("ADDRESSID") %>' Text="查 看" OnCommand="btnok_Command" />--%></td>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <div align="right">
                            <cc2:PageBar ID="pagebar" runat="server" PageSize="10" OnPageClick="pagebar_PageClick" />
                        </div>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

