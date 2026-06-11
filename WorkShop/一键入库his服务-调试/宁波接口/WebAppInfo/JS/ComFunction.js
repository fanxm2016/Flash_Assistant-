// JScript 文件
function WindowOpen(UrlPath,mwidth,mheight,isScrollbars)
{
	var S = "scrollbars=" + isScrollbars + ",";
	S += "toolbar=no,resizable=yes,"+
			"top="  + (screen.availHeight - mheight)/2 + ",height=" + mheight +
			",left="+ (screen.availWidth- mwidth)/2 + ",width=" + mwidth;
	var NewFrm = window.open(UrlPath,"_blank",S);
}

function ShowMyDialog(url,mWidth,mHeight)  {   
  if(document.all)  {   
    window.showModalDialog(url,null,"dialogWidth:"+mWidth+";dialogHeight:"+mHeight+";status:no;help:no");   
  } else {   
    window.open(url,null,"width="+mWidth+",height="+mHeight+",menubar=no,toolbar=no,location=no,scrollbars=no,status=no,modal=yes,target=_self");   
  }   
}   

function btnWatchFlowClick(keyId,flowId)
{ 
	WindowOpen('../Factory/Faclist.aspx?OperId='+keyId+"&FlowId="+flowId,640,400,"yes")
}

function GetTagPosition(aTag,obj)
{
	var leftPos = aTag.offsetLeft;
	var topPos = aTag.offsetTop ;
	do {
		aTag = aTag.offsetParent;
		leftPos	+= aTag.offsetLeft;
		topPos += aTag.offsetTop;
	} 
	while(aTag.tagName!="BODY"&&aTag.tagName!="HTML");
	obj.x=leftPos;
	obj.y=topPos;
	return obj
}

function ChangeTabVisible(tabList,selectTabId,preName,onClassName,noneClassName)
{
	var arrTab = tabList.split(",");
	if (selectTabId=="") selectTabId = arrTab[0];
	if (selectTabId=="all")
	{
		for (var j=0;j<arrTab.length;j++)
		{
			if (selectTabId==arrTab[j]) continue;
			if (document.getElementById(preName + arrTab[j])!=null) 
			  document.getElementById(preName + arrTab[j]).style.display = "";
			if (document.getElementById(arrTab[j])!=null) 
				document.getElementById(arrTab[j]).className = noneClassName;
		}
		if (document.getElementById(selectTabId)!=null) 
			document.getElementById(selectTabId).className = onClassName;
		return;
	}
	for (var j=0;j<arrTab.length;j++)
	{
		findobj = null;
		findobj = document.getElementById(preName+ arrTab[j]);
		if (findobj!=null){
			findobj.style.display = "none";}
		if (document.getElementById(arrTab[j])!=null) 
			document.getElementById(arrTab[j]).className = noneClassName;
	}
	if (document.getElementById(preName+ selectTabId)!=null) 
	  document.getElementById(preName+ selectTabId).style.display = "";
	if (document.getElementById(selectTabId)!=null) 
		document.getElementById(selectTabId).className = onClassName;
}

function OpenSelectFrm(inputTxt,inputValue,name)
{
	WindowOpen("/nbjsj/base/ListSelect.aspx?InputTxt=" + inputTxt + "&InputValue=" +
		inputValue + "&Name=" + name ,300,360,"no");
}

function BB_Print(){
 	var NewFrm = window.open("/Jspt/Base/BbPrint.aspx","_blank");
}

var nowTreeNodeChecked = false;
function ChangeTreeNodeCheck(chkTag){
  nowTreeNodeChecked = chkTag.checked;
  var m_Li = document.getElementById('li_'+ chkTag.id.replace('chk_',''));
  for (var j=0;j<m_Li.childNodes.length;j++){
    if (m_Li.childNodes[j].tagName=="UL"){
      CheckChildTreeNodes(m_Li.childNodes[j]);
    }
  }
  if (nowTreeNodeChecked==false)
    CheckParentTreeNodes(chkTag);
}

function CheckChildTreeNodes(chkNodes){
  for (var j=0;j<chkNodes.childNodes.length;j++){
    if (chkNodes.childNodes[j].tagName=="LI"){
      var m_Li = chkNodes.childNodes[j];
      for (var k=0;k<m_Li.childNodes.length;k++){
        if (m_Li.childNodes[k].tagName=="INPUT")
          m_Li.childNodes[k].checked = nowTreeNodeChecked;
        if (m_Li.childNodes[k].tagName=="UL"){
          CheckChildTreeNodes(m_Li.childNodes[k]);
        }
      }
    }
  }
}

function CheckParentTreeNodes(chkNodes){
  var aTag = chkNodes.parentNode;
  if (aTag==null||aTag.tagName=="DIV") return;
  if (aTag.id!=null&&aTag.tagName=="LI"){
    var m_chk = document.getElementById('chk_'+ aTag.id.replace('li_',''));
    if (m_chk!=null)
      m_chk.checked = nowTreeNodeChecked;
  }
  CheckParentTreeNodes(aTag);
}

function ChangeTreeNodeStatus(m_Id) {	var li_father = document.getElementById("li_" + m_Id);
	if (li_father.className == "Closed"||li_father.className == "Opened"){	
	  if (li_father.className == "Closed"){
	  li_father.className = "Opened";	}	else{	li_father.className = "Closed";	}				
	} else if (li_father.className == "MenClosed"){		
	  li_father.className = "MenOpened";}	else {	li_father.className = "MenClosed";	}				
}

function SwitchTreeNodeNote(m_Id, show)	{
	var li_father = document.getElementById("li_" + m_Id);
	if (show)	{
		var ul = document.createElement("ul");
		ul.id = "ul_note_" + m_Id;
		
		var note = document.createElement("li");
		note.className = "Child";
		
		var img = document.createElement("img");
		img.className = "s";
		img.src = "/Jspt/Images/TreeNo.gif";
		
		var span = document.createElement("span");
		span.innerHTML = "数据获取中，请稍候...";
		
		note.appendChild(img);
		note.appendChild(span);
		ul.appendChild(note);
		li_father.appendChild(ul);
	}	else	{
		var ul = document.getElementById("ul_note_" + m_Id);
		if (ul)	li_father.removeChild(ul);
	}
}

 var request = {
  QueryString : function(val) {
  var uri = self.location.search;
  var re = new RegExp("" +val+ "\=([^\&\?]*)", "ig");
  return ((uri.match(re))?(uri.match(re)[0].substr(val.length+1)):null);
 },
 QueryStrings : function() {
 var uri = window.location.search;
 var re = /\w*\=([^\&\?]*)/ig;
 var retval=[];
 while ((arr = re.exec(uri)) != null) retval.push(arr[0]);
 return retval;
 },
 setQuery : function(val1, val2) {
 var a = this.QueryStrings();
 var retval = "";
 var seted = false;
 var re = new RegExp("^" +val1+ "\=([^\&\?]*)$", "ig");
 for(var i=0; i<a.length; i++) { if (re.test(a[i])) { seted = true; a[i] = val1 +"="+ val2; } }
 retval = a.join("&");
 return "?" +retval+ (seted ? "" : (retval ? "&" : "") +val1+ "=" +val2);
 }}

function MenuLeftClose(aTag){
  var m_LeftMain = document.getElementById("LeftMain");
  var m_LeftMainDiv = document.getElementById("LeftMainDiv");
  if (m_LeftMain==null||m_LeftMainDiv==null) return;
  if (aTag.className=="BtnClose"){
    m_LeftMain.style.width = "8px";
    m_LeftMain.className="BtnOpen";
    aTag.className="BtnOpen";
    m_LeftMainDiv.style.marginLeft="-172px";
  } else {
    m_LeftMain.style.width = "180px";
    m_LeftMain.className="MenuLeft";
    m_LeftMainDiv.style.marginLeft="";
    aTag.className="BtnClose";
  }
}

var guide ={
  DrawDivWating : function(mDivName,mAlign,mHeight,cssClass) {
    var m_div = document.getElementById(mDivName);
    if (cssClass!=null&cssClass!="") cssClass = "class='" + cssClass + "'";
    if (m_div!=null) m_div.innerHTML = "<div style='line-height:"+mHeight+";text-align:"+mAlign+";' " + cssClass+">&nbsp;<img src='/Jspt/Images/Loading.gif' align='absmiddle' border='0' /> 正在获取数据...</div>";
  },
  
  SelectDept : function (id,name,moid){
    var m_Id = document.getElementById(id);
	  var date = escape(new Date());
    var arr = showModalDialog('/nbjsj/dlg/DeptSelect.aspx?key=' + date + '&MoId='+moid+'&List=' + m_Id.value,'', 
		    'dialogWidth:550px; dialogHeight:420px; status:no;resizable:yes;');
    if (arr != null) {
      var arr_list = arr.split('*');
      m_Id.value = arr_list[0];
      if (name!=''){
        var m_Name = document.getElementById(name);
        if (m_Name!=null) m_Name.value = arr_list[1];
      }
    }
  },
  SelectUser : function (id,name,moid){
    var m_Id = document.getElementById(id);
	  var date = escape(new Date());
    var arr = showModalDialog('/nbjsj/dlg/UserSelect.aspx?key=' + date + '&MoId='+moid+'&List=' + m_Id.value,'', 
		    'dialogWidth:550px; dialogHeight:420px; status:no;resizable:yes;');
    if (arr != null) {
      var arr_list = arr.split('*');
      m_Id.value = arr_list[0];
      if (name!=''){
        var m_Name = document.getElementById(name);
        if (m_Name!=null) m_Name.value = arr_list[1];
      }
    }
  },

  
  CheckForm : function(){
    var els = document.forms["aspnetForm"];
    if (!els) { els = document.aspnetForm;}
    if (!els) { els = document.forms[0];}
    if (!els) { alert("无法找到窗体。");return false};
　　for(var i=0;i<els.length;i++){
　　　if(els[i].getAttribute("check")){
　　　　var sReg = els[i].getAttribute("check");
　　　　var sVal = this.CheckGetValue(els[i]);
　　　　var reg = new RegExp(sReg,"i");//不区分大小写
　　　　if(!reg.test(sVal)){
　　　　　alert(els[i].getAttribute("warning"));
　　　　　GoBack(els[i])  
　　　　　return false;
　　　　}
　　　}
　　}
　  function GoBack(el){
　　  var sType = el.type;
　　  switch(sType){
　　　  case "text":case "hidden":case "password":case "file":
　　　  case "textarea": el.focus();var rng = el.createTextRange(); rng.collapse(false); rng.select();
　　　  case "checkbox":case "radio": var els = document.getElementsByName(el.name);els[0].focus();
　　　  case "select-one":case "select-multiple":el.focus();
　　  }
　  }
　},
　//单多选,遍历所有选项取得被选中的个数返回结果"00"表示选中两个
　//单多下拉菜单,遍历所有选项取得被选中的个数返回结果"0"表示选中一个

　CheckGetValue : function(el){
　　var sType = el.type;
　　switch(sType){
　　　case "text":case "hidden":case "password":case "file":case "textarea": return el.value;
　　　case "checkbox":case "radio": return CheckGetValueChoose(el);
　　　case "select-one":case "select-multiple": return CheckGetValueSel(el);
　　}
　　//取得radio,checkbox的选中数,用"0"来表示选中的个数,可以通过0{1,}来表示选中个数
　　function CheckGetValueChoose(el){
　　　var sValue = "";
　　　var tmpels = document.getElementsByName(el.name);
　　　for(var i=0;i<tmpels.length;i++){
　　　　if(tmpels[i].checked)
　　　　　sValue += "0";
　　　}
　　　return sValue;
　　}
　　//取得select的选中数,用"0"来表示选中的个数,我们写正则的时候就可以通过0{1,}来表示选中个数
　　function CheckGetValueSel(el){
　　　var sValue = "";
　　　for(var i=0;i<el.options.length;i++){
　　　　if(el.options[i].selected && el.options[i].value!="")
　　　　　sValue += "0";
　　　}
　　　return sValue;
　　}
　}

}

var ubb = { //maxType 0-绝对 1-总宽余额
  imgzoom : function(img,maxSize,maxType){
    if (maxType="1") maxSize =screen.availWidth - maxSize;
    if(img.width > maxSize) img.width = maxSize; 
  },
  
  AddText : function(NewCode) { 
    if (m_GuestContent==null) return;
    m_GuestContent.focus();
    var selTxt='';
    if (document.selection) selTxt = document.selection.createRange().text;   
    var range = document.selection.createRange();
    range.text=NewCode.replace("$1",selTxt);
  },
  AddEmot : function (emotName) {this.AddText("[emot]"+emotName+"[/emot]");},
  bold : function() {this.AddText("[b]$1[/b]");},
  emails : function() {this.AddText("[email]$1[/email]");},
  flash : function () {this.AddText("[flash]$1[/flash]");},
  Cdir : function () {this.AddText("[dir]$1[/dir]");},
  Crm : function () {this.AddText("[rm]$1[/rm]");},
  Cwmv : function () {this.AddText("[mp]$1[/mp]");},
  Cmov : function () {this.AddText("[qt]$1[/qt]");},
  showsize : function (size) {this.AddText("[size="+size+"]$1[/size]");},
  italicize : function () {this.AddText("[i]$1[/i]");},
  quote : function () {this.AddText("[quote]$1[/quote]");},
  showcolor : function (color) {this.AddText("[color="+color+"]$1[/color]");},
  alignTxt : function(alignFs) {this.AddText("[align="+alignFs+"]$1[/align]");},
  hyperlink : function () {this.AddText("[url]$1[/url]");},
  image : function () {this.AddText("[img]$1[/img]");},
  showcode : function () {this.AddText("\r[code]\r$1[/code]");},
  list : function () {
		  AddTxt=" [list][*]  [/*][*]  [/*][*]  [/*][/list]";
		  this.AddText(AddTxt);
  },
  showfont : function (font) {this.AddText("[face="+font+"]$1[/face]");},
  underline : function () {this.AddText("[u]$1[/u]");},
  setfly : function () {this.AddText("[fly]$1[/fly]");},
  move : function () {this.AddText("[move]$1[/move]");},
  shadow : function () {this.AddText("[SHADOW=255,blue,1]$1[/SHADOW]");},
  glow : function () {this.AddText("[glow=255,red,2]$1[/glow]");}

}
function expandcollapse(obj,row)
{
    var div = document.getElementById(obj);
    var img = document.getElementById('img' + obj);
    
    if (div.style.display == "none")
    {
        div.style.display = "block";
        if (row == 'alt')
        {
            img.src = "images/minus.gif";
        }
        else
        {
            img.src = "images/minus.gif";
        }
        img.alt = "收缩";
    }
    else
    {
        div.style.display = "none";
        if (row == 'alt')
        {
            img.src = "images/plus.gif";
        }
        else
        {
            img.src = "images/plus.gif";
        }
        img.alt = "展开";
    }
}
function expandcollapse1(obj,row)
{
    var div = document.getElementById(obj);
    var img = document.getElementById('img' + obj);
    if (div.style.display == "none")
    {
        div.style.display = "block";
        if (row == 'alt')
        {
            img.src = "../Images/HdOpen.gif";
        }
        else
        {
            img.src = "../Images/HdOpen.gif";
        }
        img.alt = "收缩";
    }
    else
    {
        div.style.display = "none";
        if (row == 'alt')
        {
            img.src = "../Images/HdClose.gif";
        }
        else
        {
            img.src = "../Images/HdClose.gif";
        }
        img.alt = "展开";
    }
}
function ShowMyDialogByValue(url,mWidth,mHeight,txtid,hidid)  
{   
    var AllValue = window.showModalDialog(url, 'window',"dialogWidth:"+mWidth+";dialogHeight:"+mHeight+";status:no;help:no")
    if(!AllValue)
        return;
    var vlist=AllValue.split(',')
    txtid.value=vlist[1];
    hidid.value=vlist[0];
} 
function MenuMouseOver(obj ,prefix, name)
{
			var p = obj.parentNode.getElementsByTagName("td");
			var p1 = getChildNames(name, "ZBBARMENUCHILD","DIV");
			for(i=0;i<p1.length;i++)
			{
				if(obj==p[i])
				{
					p[i].className = "UDQBARMENUHEADBUTTONACT";
					p1[i].className = "UDQBARMENUCHILDER";
				}
				else
				{
					p[i].className = "UDQBARMENUHEADBUTTON";
					p1[i].className = "UDQBARMENUCHILDERDIS";
				}
			}
			}

function getChildNames(obj,name,tij)
{	
    var p = document.getElementById(obj);
    
	var plist = p.getElementsByTagName(tij);
	var rlist = new Array();
	for(i=0;i<plist.length;i++)
	{
		if(plist[i].getAttribute("name") == name)
		{
			rlist[rlist.length] = plist[i];
		}
	}
	return rlist;
}
function ShowMyDialogByValue1(url,mWidth,mHeight,txtid)  
{   
    var AllValue = showModalDialog(url, 'window',"dialogWidth:"+mWidth+";dialogHeight:"+mHeight+";status:no;help:no")
    if(!AllValue)
    return;
    if(txtid.value!="")
    {
        txtid.value=txtid.value+"|"+AllValue;
    }
    else
    {
        txtid.value=AllValue;
    }
}
function oninputchange(textid,checkid)
{
   var Mytext=document.getElementById(textid);
   var Mycheck=document.getElementById(checkid);
   if(Mycheck.disabled)
   { 
      return;
   }
   if(Mytext.value.length>0)
   {
      if(isNumber(Mytext.value))
      {
          Mycheck.checked=true;
      }
      else
      {
         Mycheck.checked=false;
      }
   }
   else
   {
      Mycheck.checked=false;
   }
}
function isNumber(oNum) 
{ 
  if(!oNum) 
  return false; 
  var strP=/^\d+(\.\d+)?$/; 
  if(!strP.test(oNum)) 
  return false; 
  try
  { 
     if(parseFloat(oNum)!=oNum) 
     return false; 
  } 
  catch(ex) 
  { 
     return false; 
  } 
  return true; 
}
 function NumText(textid)
 {
    var Text=document.getElementById(textid);
    if(isNumber(Text.value)==false)
    {
        alert("请输入数字")
        return 
    }
 }
   function oncheck(textid,checkid)
   {
      var Mytext=document.getElementById(textid);
      var Mycheck=document.getElementById(checkid);
      if(Mytext.value.length>0)
      {
         if(isNumber(Mytext.value))
         {
             //Mycheck.checked=true;
         }
         else
         {
           Mycheck.checked=false;
         }
       }
   }
   function divopenendclose(divid)
   {
      var id=document.getElementById(divid);
      if(id.style.display=="none")
      {
         id.style.display="block";
      }
      else
      {
         id.style.display="none";
      }
   }
 function TwoNumSum(txtid,num1,num2,checkid,txtmoney,Price)
 {
    var num=num1-num2;
    var MyPrice=parseFloat(num,10)*parseFloat(Price,10);
    MyPrice=Math.round(MyPrice*100)/100;
    var Mycheck=document.getElementById(checkid);
    var Mytext=document.getElementById(txtid);
    var Mymoney=document.getElementById(txtmoney);
    if(Mycheck.checked)
    {
       var strP = MyPrice.toString();
       if (strP.indexOf(".") > -1)
       {
            if (strP.length == strP.indexOf(".") + 2)
                strP += "0";
       }
       else
            strP += ".00";
       Mytext.value=num;
       Mymoney.value=strP;
    }
    else
    {
       Mytext.value="";
       Mymoney.value="";
    }
 }
 function getnum(txtPh,txtid,checkid,num,PH)
 {
     var Mycheck=document.getElementById(checkid);
     var Mytext=document.getElementById(txtid);
     var MyPh=document.getElementById(txtPh);
     if(Mycheck.checked)
     {
       Mytext.value=num;
       MyPh.value=PH;
     }
     else
     {
       Mytext.value="";
       MyPh.value="";
     }
 }
 function ProGetNum(textid,checkid,Num)
 {
    var MyText=document.getElementById(textid);
    var Mycheck=document.getElementById(checkid);
    if(Mycheck.checked)
     {
       MyText.value=Num;
     }
     else
     {
       MyText.value="";
     }
 }
 function ChangeMoney(MyMoney)
 {
    var signa=0;
    var ll=MyMoney.length;
    if(ll%3==1)
    {
       tmp="00"+tmp;   
       signa=2;
    }
    if(ll%3==2)
    {
       tmp="0"+tmp;   
       signa=1;
    }
    var tt=(tmp.length)/3;   
    var mm=new   Array();   
    for(var   i=0;i<tt;i++)
    {   
       mm[i]=tmp.substring(i*3,3+i*3)   
    }
    var   vv=""   
    for(var i=0;i<mm.length;i++)
    {
       vv+=mm[i]+",";
    }   
    MyMoney=vv.substring(signa,vv.length-1);   
 }
 function GetDivByIdOpen(ID)
 {
    var MYDIV=document.getElementById(ID);
    MYDIV.style.display='block';
 }
 function CloseDivByText(t1,t2,t3,t4,t5,t6,t7,t8,t9,t10,t11,ID)
 {
     document.getElementById(t1).value="";
     document.getElementById(t2).value="";
     document.getElementById(t3).value="";
     document.getElementById(t4).value="";
     document.getElementById(t5).value="";
     document.getElementById(t6).value="";
     document.getElementById(t7).value="";
     document.getElementById(t8).value="";
     document.getElementById(t9).value="";
     document.getElementById(t10).value="";
     document.getElementById(t11).value="";
     document.getElementById(ID).style.display='none';
 }
 function closeaddress(I_div,t1,t2,t3)
    {
        var txt1=document.getElementById(t1).value;
        var txt2=document.getElementById(t2).value;
        var txt3=document.getElementById(t3).value;
            if(txt1!="")
                txt1="";
            if(txt2!="")
                txt2="";
            if(txt3!="")
                txt3="";
         document.getElementById(I_div).style.display='none';
         return false;
    }
function GetMessAgeSendPre(gridview)
{
    var ms="";
    var Mygridview=document.getElementById(gridview);
    for( k=0;k<Mygridview.rows.length;k++)
    {
        var check=Mygridview.rows(k).cells(4).children(0);
        if(check.checked)
        {
            if(ms=="")
            {
                ms=Mygridview.rows(k).cells(2).innerText+"(" + Mygridview.Rows(k).Cells(1).innerText + ")";
            }
            else
            {
                ms="|"+Mygridview.rows(k).cells(2).innerText+"(" + Mygridview.Rows(k).Cells(1).innerText + ")";
            }
        }
    }
    window.returnValue = ms;
    window.close();
}

function isctype(character){
 if (character>=48 && character<=57) //数字
  return 1;
 if (character>=65 && character<=90) //大写字母
  return 2;
 if (character>=97 && character<=122) //小写
  return 4;
 else
  return 8; //特殊字符
}
function getContent()
{
    var str= trim(NicEditor.nicInstances[0].getContent());
    return str;
}
function bitTotal(num){
 modes=0;
 for (i=0;i<4;i++){
  if (num & 1) modes++;
  num>>>=1;
 }
 return modes;
}

function checkStrong(sPW){
 Modes=0;
 for (i=0;i<sPW.length;i++){
  Modes|=isctype(sPW.charCodeAt(i));
 }
 return bitTotal(Modes);
}
function EvalPwd(pw){
pwd = pw.value;
 O_color="#F1F1F1";
 L_color="#FF0000";
 M_color="#FF9900";
 H_color="#00CC66";
 if (pwd.length<6){
  Lcolor=Mcolor=Hcolor=O_color;
 }
 else{
  S_level=checkStrong(pwd);
  switch(S_level)  {
   case 0:
    Lcolor=Mcolor=Hcolor=O_color;
   case 1:
    Lcolor=L_color;
    Mcolor=Hcolor=O_color;
    break;
   case 2:
    Lcolor=Mcolor=M_color;
    Hcolor=O_color;
    break;
   default:
    Lcolor=Mcolor=Hcolor=H_color;
    }
  }
 document.getElementById("iWeak").style.background=Lcolor;
 document.getElementById("iMedium").style.background=Mcolor;
 document.getElementById("iStrong").style.background=Hcolor;
 return;
}