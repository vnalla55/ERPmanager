$(document).ready(function () {
    var poListGridState = localStorage.getItem("POListGrid");
    if (poListGridState) {
        var grid = $("#POListGrid").data("kendoGrid");
        grid.setOptions(JSON.parse(poListGridState));
    }
    var POOpenListGridState = localStorage.getItem("POOpenListGrid");
    if (POOpenListGridState) {
        var grid = $("#POOpenListGrid").data("kendoGrid");
        grid.setOptions(JSON.parse(POOpenListGridState));
    }
    var CloseListGridState = localStorage.getItem("CloseListGrid");
    if (CloseListGridState) {
        var grid = $("#CloseListGrid").data("kendoGrid");
        grid.setOptions(JSON.parse(CloseListGridState));
    }
    let gridPOList = $("#POListGrid").data("kendoGrid");
    let gridPOOpenList = $("#POOpenListGrid").data("kendoGrid");
    let gridPOCloseList = $("#CloseListGrid").data("kendoGrid");

    bindGridHeaderClickEvent(gridPOList);
    bindGridHeaderClickEvent(gridPOOpenList);
    bindGridHeaderClickEvent(gridPOCloseList);
  
});
$(window).on('beforeunload', function () {
    var poListGrid = $("#POListGrid").data("kendoGrid");
    if (poListGrid) {
        var poListGridState = poListGrid.getOptions();
        localStorage.setItem("POListGrid", kendo.stringify(poListGridState));
    }

    var poOpenListGrid = $("#POOpenListGrid").data("kendoGrid");
    if (poOpenListGrid) {
        var poOpenListGridState = poOpenListGrid.getOptions();
        localStorage.setItem("POOpenListGrid", kendo.stringify(poOpenListGridState));
    }

    var closeListGrid = $("#CloseListGrid").data("kendoGrid");
    if (closeListGrid) {
        var closeListGridState = closeListGrid.getOptions();
        localStorage.setItem("CloseListGrid", kendo.stringify(closeListGridState));
    }
});

//let sortedField = null;


