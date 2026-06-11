<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderInfoView.aspx.cs" Inherits="GoodsInfo_OrderInfoView" Theme="Blue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <table border="0" cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="right" style="padding-right: 20px" height="50" valign="middle">
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="right">当前选中药品总金额：</td>
                        <td style="color:red"><asp:Label ID="L_MessAge" runat="server" CssClass="lablemessage"></asp:Label></td>
                        <td width="20"></td>
                        <td><asp:Label ID="L_CorpName" runat="server"></asp:Label></td>
                        <td width="5"></td>
                        <td><asp:Label ID="L_Address" runat="server"></asp:Label></td>
                        <td width="5"></td>
                        <td><asp:Button ID="btnOk" runat="server" CssClass="bluebutton" Text="确认收货"  OnClick="btnOk_Click" /></td>
                        <td width="5"></td>
                        <td><asp:Button ID="btnNO" runat="server" CssClass="bluebutton" Text="现场退货" OnClick="btnNO_Click"  /></td>
                    </tr>
                </table>
                
            </td>
        </tr>
        <tr>
            <td align="center" valign="top">
                <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                    SkinID="MyGridView">
                    <Columns>
                        <asp:TemplateField ControlStyle-BorderWidth="0">
                            <HeaderTemplate>
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td width="3%" align="left" height="30">序号
                                        </td>
                                        <td width="10%" align="left" height="30">站点
                                        </td>
                                        <td width="15%" align="left" height="30">药品名称/规格
                                        </td>
                                        <td width="13%" align="left">生产厂家
                                        </td>
                                        <td width="5%" align="left">单位
                                        </td>
                                        <td width="5%" align="left">采购数量
                                        </td>
                                        <td width="8%" align="center">批号
                                        </td>
                                        <td width="8%" align="center">效期
                                        </td>
                                        <td width="8%" align="center">发票
                                        </td>
                                        <td width="5%" align="center">配送数量
                                        </td>
                                        <td width="5%" align="center">收货数量
                                        </td>
                                        <td width="5%" align="center">单价
                                        </td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td width="3%" align="center"><%# Container.DataItemIndex+1%></td>
                                        <td width="10%" align="left"><%# Eval("AddressName")%>
                                        </td>
                                        <td width="15%" align="left">
                                            <%# Eval("productName")%>(<%# Eval("goodsName")%>)/<%# Eval("outlook")%></td>
                                        <td width="13%" align="left">
                                            <%# Eval("companyNameSc")%>
                                        </td>
                                        <td width="5%" align="left">
                                            <%# Eval("unit")%>
                                        </td>
                                        <td width="5%" align="left">
                                            <%# Eval("OrderAmount", "{0:0.##}")%>
                                        </td>
                                        
                                        <td width="8%" align="center">
                                            <%# Eval("batchCode")%>
                                        </td>
                                        <td width="8%" align="center">
                                            <%# Eval("periodDate")%>
                                        </td>
                                        <td width="8%" align="center">
                                            <%# Eval("invoiceid")%>
                                        </td>
                                        <td width="5%" align="center">
                                            <%# Eval("distributeCount", "{0:0.##}")%>
                                        </td>
                                        <td width="5%" align="center">
                                            <asp:TextBox ID="txt_num" runat="server" Text='<%# Eval("distributeCount", "{0:0.##}")%>' Width="50" CssClass="text"></asp:TextBox>
                                        </td>
                                        <td width="5%" align="center">
                                            <asp:HiddenField ID="hid_price" runat="server" Value='<%#Eval("purchasePrice") %>' />
                                            <%# Eval("purchasePrice", "{0:0.##}")%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <asp:HiddenField ID="Hid_OrderId" runat="server" Value='<%#Eval("orderid") %>' />
                                        <td colspan="5" height="10" class="grvbottom"></td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <ControlStyle BorderWidth="0px"></ControlStyle>
                        </asp:TemplateField>
                        <asp:TemplateField ControlStyle-BorderWidth="0" ItemStyle-Width="20">
                            <HeaderTemplate>
                                <asp:CheckBox ID="checkall" AutoPostBack="True" runat="server" OnCheckedChanged="checkall_CheckedChanged" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" />
                            </ItemTemplate>
                            <ControlStyle BorderWidth="0px" />
                            <ItemStyle Width="20px"></ItemStyle>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
            <%--<asp:TextBox ID="txt_test" runat="server"></asp:TextBox>--%>
    <asp:HiddenField ID="Hid_OrderNo" runat="server" />
    <asp:HiddenField ID="Hid_AddressId" runat="server" />
    <asp:HiddenField ID="Hid_Provider" runat="server" />
 </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

