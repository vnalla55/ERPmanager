$(document).ready(function () {
    let gridPOList = $("#POListGrid").data("kendoGrid");
    let gridPOOpenList = $("#POOpenListGrid").data("kendoGrid");
    let gridPOCloseList = $("#CloseListGrid").data("kendoGrid");

    // Apply stored sort state for each grid
    applyGridSortState(gridPOList, "POListGrid");
    applyGridSortState(gridPOOpenList, "POOpenListGrid");
    applyGridSortState(gridPOCloseList, "CloseListGrid");

    // After applying the sort state, highlight the sorted columns for each grid
    highlightSortedColumn(gridPOList);
    highlightSortedColumn(gridPOOpenList);
    highlightSortedColumn(gridPOCloseList);
});

function highlightSortedColumn(grid) {
    // Remove existing highlights only for the current grid's headers
    grid.wrapper.find(".k-grid-header .k-header").removeClass("sort-highlight");

    // Get the sorted field for the current grid
    let sortedFields = grid.dataSource.sort();
    if (sortedFields && sortedFields.length > 0) {
        // Apply the highlight to the sorted column header
        sortedFields.forEach(function (sortField) {
            let columnHeader = grid.wrapper.find(".k-grid-header th[data-field='" + sortField.field + "']");
            columnHeader.addClass("sort-highlight");
        });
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
function applyGridSortState(grid, gridId) {
    let storedSort = localStorage.getItem(gridId + "-sort");
    if (storedSort) {
        let sortInfo = JSON.parse(storedSort);
        grid.dataSource.sort({ field: sortInfo.field, dir: sortInfo.dir });
    }
}