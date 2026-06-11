<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderReturn.aspx.cs" Inherits="GoodsInfo_OrderReturn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center" valign="middle" height="50">
                        <asp:HiddenField ID="Hid" runat="server" />
                        <%--<asp:TextBox ID="txt_Message" runat="server" Width="500"></asp:TextBox>--%>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%" OnRowDataBound="GridView_RowDataBound"
                            SkinID="MyGridView">
                            <Columns>
                                <asp:BoundField DataField="ADDRESSNAME" HeaderText="站点名称" />
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <asp:BoundField DataField="orderid" HeaderText="订单明细" />
                                <asp:BoundField DataField="GOODSID" HeaderText="药品ID" />
                                <asp:BoundField DataField="goodsname" HeaderText="品名规格" />
                                <asp:BoundField DataField="SELLPRICE" HeaderText="单价" 
                                    DataFormatString="{0:0.##}" />
                                <asp:BoundField DataField="HISPRICE" HeaderText="HIS单价" />
                                <asp:BoundField DataField="ITEMNAME" HeaderText="项目名称" />
                                <asp:BoundField DataField="PRODUCER" HeaderText="生产厂家" />
                                <asp:BoundField DataField="USEUNIT" HeaderText="单位" />
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商" />
                                <asp:BoundField DataField="HISPROVIDERNAME" HeaderText="HIS供应商" Visible="false"  />
                                <asp:TemplateField HeaderText="HIS供应商" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                         <asp:HiddenField ID="Hid_OrderId" runat="server" Value='<%#Eval("OrderId") %>' />
                                        <asp:HiddenField ID="Hid_HisProvider" runat="server" Value='<%#Eval("HisProvider") %>' />
                                        <asp:DropDownList ID="ddl_HisProvider" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_HisProvider_SelectedIndexChanged"></asp:DropDownList>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="OrderAmount" HeaderText="采购数量" DataFormatString="{0:0.##}" />
                                <asp:BoundField DataField="Memo" HeaderText="备注" />
                                <asp:TemplateField HeaderText="操作" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Button ID="btn_Ok" runat="server" Text="确认修改" OnClientClick="javascript:return confirm('需要品种重新对码后在确认！')" CommandArgument='<%# Eval("Orderid") %>' CssClass="bluebutton" OnCommand="btn_Ok_Command" />&nbsp;
                                <asp:Button ID="btn_No" runat="server" Text="删 除" OnClientClick="javascript:return confirm('确定删除吗？')" CommandArgument='<%# Eval("Orderid") %>' CssClass="bluebutton" OnCommand="btn_No_Command" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="170"></ItemStyle>    
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

                   