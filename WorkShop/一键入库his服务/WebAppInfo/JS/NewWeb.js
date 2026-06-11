function TitleUrl(DivId, UrlPath) {
    document.getElementsByTagName("Table1").className = "titlediv";
    document.getElementById(DivId).className = "titleLink";
    parent.frames['mainFrame'].window.location.href = UrlPath
} 
function TopUrl(UrlPath) {
    parent.frames['mainFrame'].window.location.href = UrlPath
}
function TitleUrl(UrlPath) {
    //alert("测试");
    window.location.href = UrlPath
}
function CutNum(TextNum) {
    var text = document.getElementById(TextNum);
    if (isNaN(text) && Number(text.value)>1) {
        var aa = parseInt(text.value) - parseInt(1);
        text.value = aa;
    }
}
function AddNum(TextNum) {
    var text = document.getElementById(TextNum);
    if (isNaN(text)) {
        var aa = parseInt(text.value) + parseInt(1);
        text.value = aa;
    }
}