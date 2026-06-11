<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderCheck.aspx.cs" Inherits="GoodsInfo_OrderCheck" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td height="20" colspan="2"></td>
                </tr>
                <tr>
                    <td align="left" valign="middle" height="50" width="100%" style="padding-left: 20px;">
                        <table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td width="100" align="right">选择站点：</td>
                                <td width="150" align="left">
                                    <asp:DropDownList ID="ddl_address" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_address_SelectedIndexChanged">
                                    </asp:DropDownList></td>
                                <td>
                                    <asp:Label ID="L_Text" runat="server"></asp:Label></td>
                                <td width="100" align="center">
                                    <asp:Button ID="btn_Qr" runat="server" CssClass="bluebutton" Text="确 认" OnClientClick="javascript:return confirm('站点确认无误？')" Width="80" OnClick="btn_Qr_Click" /></td>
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
                            <%--<tr>
                                <td colspan="5"><asp:TextBox ID="txt_test" runat="server"></asp:TextBox></td>
                            </tr>--%>
                        </table>
                    </td>
                    <td align="right" valign="middle" height="50" width="50%" style="padding-right: 20px;">
                        <%--<table border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td width="100" align="right">需求情况：</td>
                                <td width="150" align="left">
                                    <asp:DropDownList ID="ddl_xq" runat="server">
                                        <asp:ListItem Value="0" Text="普通订单"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="急救药品临时单"></asp:ListItem>
                                    </asp:DropDownList></td>
                                <td width="80" align="right">备注：</td>
                                <td align="left" width="260">
                                    <asp:TextBox ID="txt_memo" runat="server" CssClass="text"></asp:TextBox></td>
                                <td width="150" align="center">
                                    <asp:Button ID="btnOk" runat="server" CssClass="bluebutton" Text="生成采购订单" OnClientClick="javascript:return confirm('确定生成采购单？')" Width="120" OnClick="btnOk_Click" /></td>
                            </tr>
                        </table>--%>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top" colspan="2">
                        <asp:GridView ID="MyGridView" runat="server" AutoGenerateColumns="false" Width="100%"
                            SkinID="MyGridView" OnRowDataBound="MyGridView_RowDataBound">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkSelectAll" runat="server"
                                      AutoPostBack="True"
                                      OnCheckedChanged="chkSelectAll_CheckedChanged"
                                      ToolTip="全选/取消全选" />
                                    </HeaderTemplate>
                                    <ItemTemplate >
                                    <div style="text-align: center;">
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="sortid" HeaderText="序号" />
                                <asp:BoundField DataField="CREATETIME" HeaderText="创建时间" />
                                <asp:BoundField DataField="ORDERNO" HeaderText="订单号" Visible="true"  />
                                <asp:BoundField DataField="GOODSCODE" HeaderText="药品ID" />
                                <asp:BoundField DataField="goodsName" HeaderText="商品名" />
                                <asp:BoundField DataField="spec" HeaderText="规格" />
                                <asp:BoundField DataField="producer" HeaderText="生产厂家" />
                                <asp:BoundField DataField="USEUNIT" HeaderText="单位" />
                                <asp:BoundField DataField="SELLPRICE" HeaderText="单价" />
                                <asp:TemplateField HeaderText="HIS单价" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txt_SellPrice" runat="server" CssClass="text" Text='<%#Eval("HisPrice") %>' Width="80" OnTextChanged="txt_HisPrice_TextChanged" AutoPostBack="true"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SUMMONEY" HeaderText="金额" />
                                <asp:BoundField DataField="PROVIDERNAME" HeaderText="供应商" />
                                <asp:BoundField DataField="HISPROVIDERNAME" HeaderText="供应商" Visible="false"  />
                                <asp:TemplateField HeaderText="HIS供应商" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="Hid_HisProvider" runat="server" Value='<%#Eval("HisProvider") %>' />
                                        <asp:DropDownList ID="ddl_HisProvider" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_HisProvider_SelectedIndexChanged"></asp:DropDownList>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="数量" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="Hid_OrderId" runat="server" Value='<%#Eval("OrderId") %>' />
                                        <asp:TextBox ID="txt_Amount" runat="server" CssClass="text" Text='<%#Eval("OrderAmount") %>' Width="100" OnTextChanged="txt_Amount_TextChanged" AutoPostBack="true"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px"></ItemStyle>
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="保存" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60">
                                    <ItemTemplate>
                                        <asp:Button ID="btnedit" runat="server" CssClass="btnedit" CommandArgument='<%# Container.DataItemIndex %>' OnCommand="btnedit_Command" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="60px"></ItemStyle>
                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                        <%--<div align="right">
                            <cc2:PageBar ID="pagebar" runat="server" PageSize="20" OnPageClick="pagebar_PageClick" />
                        </div>--%>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
