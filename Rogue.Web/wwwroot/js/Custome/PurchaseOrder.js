$(document).ready(function () {
    let gridPOList = $("#POListGrid").data("kendoGrid");
    let gridPOOpenList = $("#POOpenListGrid").data("kendoGrid");
    let gridPOCloseList = $("#CloseListGrid").data("kendoGrid");

    bindGridHeaderClickEvent(gridPOList);
    bindGridHeaderClickEvent(gridPOOpenList);
    bindGridHeaderClickEvent(gridPOCloseList);
  
});
//let sortedField = null;


