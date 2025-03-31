$(document).ready(function () {
    let gridPOList = $("#POListGrid").data("kendoGrid");
    let gridPOOpenList = $("#POOpenListGrid").data("kendoGrid");
    let gridPOCloseList = $("#CloseListGrid").data("kendoGrid");

    bindGridHeaderClickEvent(gridPOList);
    bindGridHeaderClickEvent(gridPOOpenList);
    bindGridHeaderClickEvent(gridPOCloseList);
  
});
//let sortedField = null;

function highlightSortedColumn(grid, columnName, sortDirection) {
    // Remove existing highlights only for the current grid's headers
    let sortedField = GetHighlightInfoFromLocalStorage(grid, grid.wrapper.attr('id'));
    grid.wrapper.find(".k-grid-header .k-header").removeClass("sort-highlight");

    if (sortedField ==null) {
        // Get the sorted field for the current grid
        let columnHeader = grid.wrapper.find(".k-grid-header th[data-field='" + columnName + "']");
        columnHeader.addClass("sort-highlight");
    }
    else {
        let columnHeader = grid.wrapper.find(".k-grid-header th[data-field='" + sortedField + "']");
        columnHeader.addClass("sort-highlight");
    }
   
}


// Function to store the sorted column and order in localStorage
function storeGridSortState(grid, gridId) {
    let sort = grid.dataSource.sort();
    if (sort && sort.length > 0) {
        let sortInfo = {
            field: sort[0].field,
            dir: sort[0].dir
        };
        localStorage.setItem(gridId + "-sort", JSON.stringify(sortInfo));
    } else {
        // If no sorting is applied, clear any stored sorting info
        localStorage.removeItem(gridId + "-sort");
    }
}

// Function to apply the stored sorting state from localStorage
function GetHighlightInfoFromLocalStorage(grid, gridId) {
    let storedSort = localStorage.getItem(gridId + "-sort");
    let sortedField = null;

    if (storedSort) {
        let sortInfo = JSON.parse(storedSort);
        sortedField = sortInfo.field;
    }

    return sortedField;
}

function bindGridHeaderClickEvent(grid) {
    grid.wrapper.on("click", ".k-grid-header th", function () {
        let columnName = $(this).data("field");
        highlightSortedColumn(grid, columnName, 0);
        storeGridSortState(grid, grid.wrapper.attr('id'));
    });
}
