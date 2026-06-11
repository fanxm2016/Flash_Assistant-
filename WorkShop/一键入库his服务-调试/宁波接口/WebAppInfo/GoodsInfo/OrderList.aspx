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
                        </td>
                        <td align="right" width="80" height="30">药品名称：
                        </td>
                        <td align="left">
                            <asp:TextBox  ID="tb_goodsName" runat="server" Width="100"></asp:TextBox>
                        </td>
                         <td align="right" width="80" height="30">配送商：
                         </td>
                         <td align="left">
                             <asp:DropDownList ID="ddl_producer" runat="server" Width="100"></asp:DropDownList>
               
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
                            SkinID="MyGridView" OnRowDataBound="MyGridView_RowDataBound">
                            <Columns>
                                 <asp:BoundField DataField="ADDRESSNAME" HeaderText="站点名称" >
                                    <ItemStyle Width="69px" />
                                    <HeaderStyle Width="69px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间">
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle Width="100px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ORDERNO" HeaderText="订单号" Visible="true"   >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle Width="60px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="GOODSCODE" HeaderText="药品ID"  >
                                    <ItemStyle Width="100px" />
                                    <HeaderStyle Width="100px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="GOODSNAME" HeaderText="药品名称"  >
                                    <ItemStyle Width="260px" />
                                    <HeaderStyle Width="260px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="SELLPRICE" HeaderText="单价"  >
                                    <ItemStyle Width="80px" />
                                    <HeaderStyle Width="80px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="SPEC" HeaderText="规格"  >
                                    <ItemStyle Width="250px" />
                                    <HeaderStyle Width="250px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="PRODUCER" HeaderText="生产厂家" >
                                    <ItemStyle Width="300px" />
                                    <HeaderStyle Width="300px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="USEUNIT" HeaderText="单位" />
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商"  >
                                    <ItemStyle Width="200px" />
                                    <HeaderStyle Width="200px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="OrderAmount" HeaderText="采购数量"  >
                                    <ItemStyle Width="60px" />
                                    <HeaderStyle Width="60px" />
                                </asp:BoundField>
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
        <!-- 在此处放置 LayDate 的脚本引用及初始化 -->
    <script src="~/laydate/laydate.js"></script>
    <script type="text/javascript">
        // 注意：一定要用 ClientID 才能在 Browser 端正确找到 <input> 元素
        laydate.render({
            elem: '#<%= txt_sdate.ClientID %>',
        type: 'datetime',
        format: 'yyyy-MM-dd HH:mm:ss',
        trigger: 'click',
        istoday: true
      });
      laydate.render({
        elem: '#<%= txt_edate.ClientID %>',
          type: 'datetime',
          format: 'yyyy-MM-dd HH:mm:ss',
          trigger: 'click',
          istoday: true
      });
    </script>
</asp:Content>

