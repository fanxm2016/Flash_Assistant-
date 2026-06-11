<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderList.aspx.cs" Inherits="GoodsInfo_OrderList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <table border="0" cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center" valign="middle" height="50">
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="right" width="80" height="30">采购时间：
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
                        </td>
                        <td align="right" width="80" height="30">站点：
                        </td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_address" runat="server" Width="100"></asp:DropDownList>
                        </td>
                        <td align="right" width="80" height="30">品种信息：
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_name" runat="server" CssClass="text" Width="150"></asp:TextBox>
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
                            SkinID="MyGridView">
                            <Columns>
                                 <asp:BoundField DataField="ADDRESSNAME" HeaderText="站点名称" />
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <asp:BoundField DataField="GOODSNAME" HeaderText="药品名称" />
                                <asp:BoundField DataField="SPEC" HeaderText="规格" />
                                <asp:BoundField DataField="PRODUCER" HeaderText="生产厂家" />
                                <asp:BoundField DataField="USEUNIT" HeaderText="单位" />
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商" />
                                <asp:BoundField DataField="OrderAmount" HeaderText="采购数量" />
                                <asp:BoundField DataField="ORDERSTATE" HeaderText="状态" />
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

