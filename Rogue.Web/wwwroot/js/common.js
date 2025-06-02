$(document).ready(function () {
   

    $("#main-nav").mCustomScrollbar({
        theme: "minimal"
    });

    $('#dismiss, .menuoverlay').on('click', function () {
        $('#sidebar').removeClass('active');
        $('.menuoverlay').removeClass('active');
    });

    $('#sidebarCollapse').on('click', function () {
        $('#sidebar').addClass('active');
        $('.menuoverlay').addClass('active');
        $('.collapse.in').toggleClass('in');
        $('a[aria-expanded=true]').attr('aria-expanded', 'false');
    });

    $(document).ajaxStart(function () {
        showLoader();
    });
    $(document).ajaxComplete(function (event, xhr, settings) {
        if (xhr.status == 401) {
            location.reload(true);
        }
        if (typeof skipGlobalLoader === 'undefined' || !skipGlobalLoader) {
            hideLoader();
        }
    });

    $(".DecimalsTwoFixed").on('blur', function () {
        var currentObj = $(this);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    });

    $(".DecimalsThreeFixed").on('blur', function () {
        var currentObj = $(this);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(3);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    });

    $(".bs-searchbox").hide();
});


$(function () {
    $('#main-menu').smartmenus({
        subMenusSubOffsetX: 1
        , subMenusSubOffsetY: -8
    });
    $('#main-menu').smartmenus('keyboardSetHotkey', 123, 'shiftKey');
});

function showLoader() {
    $('#divLoading').show();

}

const originalHideLoader = window.hideLoader;

window.hideLoader = function () {
    if (suppressGlobalHideLoader) {
        return;
    }
    originalHideLoader();
};

function hideLoader() {
    $('#divLoading').hide();
}

function findValueInArray(value, arr) {
    if (arr != null) {
        for (var i = 0; i < arr.length; i++) {
            var name = arr[i];
            if (name == value) {
                return true;
            }
        }
        return false;
    }
}

function AproveRejectReason(appRejBy, reason,status) {
    $("#modal-common-aprprej").modal('show');
    if (status == 0) {
        $("#modal-common-aprprej #lblReason").text("Reject Reason");
        $("#modal-common-aprprej #lblAprRejBy").text("Reject By");
        $("#modal-common-aprprej .modal-title").text("Rejected");
    }
    else {
        $("#modal-common-aprprej #lblReason").text("Approve Reason");
        $("#modal-common-aprprej #lblAprRejBy").text("Approve By");
        $("#modal-common-aprprej .modal-title").text("Approved");
    }
    $("#modal-common-aprprej #txtAprRejBy").text(appRejBy);
    $("#modal-common-aprprej #txtReason").text(reason);
}

function GetGridDataSourceRequest(gridName) {
    var grid = $("#" + gridName).data("kendoGrid");
    var parameterMap = grid.dataSource.transport.parameterMap;
    var sortData = grid.dataSource.sort();
    var filterData = grid.dataSource.filter();
    if (filterData != null && filterData != '') {
        $.each(filterData.filters, function (i, item) {
            item.value = isNaN(item.value) == true ? item.value.replace('&', '%26') : item.value;
            item.field = isNaN(item.field) == true ? item.field.replace('&', '%26') : item.field;
            item.value = isNaN(item.value) == true ? item.value.replace('#', '%23') : item.value;
        });
    }
    var groupData = grid.dataSource.group();
    var pageSizeData = grid.dataSource.pageSize();
    var pageData = grid.dataSource.page();
    var data = parameterMap({ sort: sortData, filter: filterData, group: groupData, page: pageData, pageSize: pageSizeData });
    var request = decodeURIComponent($.param(data));
    return request;
}

function onGridColumnResize(e) {
    var grid = e.sender;
    var columnWidths = {};

    var gridName = grid.element.attr('id');

    grid.columns.forEach(function (column) {
        columnWidths[column.field] = column.width;
    });

    $.ajax({
        url: '/Common/SaveColumnWidths', 
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            GridName: gridName, 
            ColumnWidths: columnWidths
        }),
        success: function (response) {
            console.log('Column width updated successfully');
        },
        error: function (err) {
            console.log('Error updating column width', err);
        }
    });
}
function SaveGridChanges(e) {
    var grid = e.sender;

    setTimeout(function () {
        var resizedColumn = e.column;
        var newWidth = e.newWidth;

        var columnList = [];
        var allColumns = [];

        // Add resized column (if any)
        if (resizedColumn) {
            columnList.push({
                ColumnName: resizedColumn.field,
                DisplayName: resizedColumn.title,
                IsVisible: true,
                ColumnWidth: newWidth || resizedColumn.width
            });
        }

        // Add all columns to allColumns array
        grid.columns.forEach(function (col) {
            let colData = {
                ColumnName: col.field,
                DisplayName: col.title,
                IsVisible: col.hidden ? false : true,
                ColumnWidth: parseInt(col.width) || 100
            };
            allColumns.push(colData);
        });

        // Get updated sort info
        var sortInfo = grid.dataSource.sort();
        var sortColumn = null;
        var sortDir = null;

        if (sortInfo && sortInfo.length > 0) {
            sortColumn = sortInfo[0].field;
            sortDir = sortInfo[0].dir;

            // 🔁 Add sorted column to columnList if it's not already there
            var alreadyExists = columnList.some(c => c.ColumnName === sortColumn);
            if (!alreadyExists) {
                var sortedCol = grid.columns.find(c => c.field === sortColumn);
                if (sortedCol) {
                    columnList.push({
                        ColumnName: sortedCol.field,
                        DisplayName: sortedCol.title,
                        IsVisible: sortedCol.hidden ? false : true,
                        ColumnWidth: parseInt(sortedCol.width) || 100
                    });
                }
            }
        }

        var gridName = grid.element.attr("id");
        if (gridName.toLowerCase().endsWith("grid")) {
            gridName = gridName.slice(0, gridName.length - 4);
        }

        if (gridName.toLowerCase().startsWith("grid")) {
            gridName = gridName.slice(4);
        }

        $.ajax({
            url: '/Common/SaveGridColumnWidth',
            type: "POST",
            data: {
                columnList: columnList,
                allColumns: allColumns,
                gridName: gridName,
                sortColumn: sortColumn,
                sortDirection: sortDir
            },
            success: function (response) {
                if (response.Code == 200) {
                   // toastr.success("Grid changes saved successfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    }, 100); // Allow Kendo to finish sorting first
}


function SaveApprovedJobTicketGrid(e) {
    var grid = e.sender;

    setTimeout(function () {
        var resizedColumn = e.column;
        var newWidth = e.newWidth;

        var columnList = [];
        var allColumns = [];

        // Add resized column (if any)
        if (resizedColumn) {
            columnList.push({
                ColumnName: resizedColumn.field,
                DisplayName: resizedColumn.title,
                IsVisible: true,
                ColumnWidth: newWidth || resizedColumn.width
            });
        }

        // Add all columns to allColumns array
        grid.columns.forEach(function (col) {
            let colData = {
                ColumnName: col.field,
                DisplayName: col.title,
                IsVisible: col.hidden ? false : true,
                ColumnWidth: parseInt(col.width) || 100
            };
            allColumns.push(colData);
        });

        // Get updated sort info
        var sortInfo = grid.dataSource.sort();
        var sortColumn = null;
        var sortDir = null;

        if (sortInfo && sortInfo.length > 0) {
            sortColumn = sortInfo[0].field;
            sortDir = sortInfo[0].dir;

            // 🔁 Add sorted column to columnList if it's not already there
            var alreadyExists = columnList.some(c => c.ColumnName === sortColumn);
            if (!alreadyExists) {
                var sortedCol = grid.columns.find(c => c.field === sortColumn);
                if (sortedCol) {
                    columnList.push({
                        ColumnName: sortedCol.field,
                        DisplayName: sortedCol.title,
                        IsVisible: sortedCol.hidden ? false : true,
                        ColumnWidth: parseInt(sortedCol.width) || 100
                    });
                }
            }
        }

        var gridName = "JobTicketApproved";


        $.ajax({
            url: '/Common/SaveGridColumnWidth',
            type: "POST",
            data: {
                columnList: columnList,
                allColumns: allColumns,
                gridName: gridName,
                sortColumn: sortColumn,
                sortDirection: sortDir
            },
            success: function (response) {
                if (response.Code == 200) {
                    //   toastr.success("Grid changes saved successfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    }, 100); // Allow Kendo to finish sorting first
}
function highlightSortedColumn(grid, columnName, isInitialRender) {
    // Remove existing highlights only for the current grid's headers
    let sortedField = GetHighlightInfoFromLocalStorage(grid, grid.wrapper.attr('id'));
    grid.wrapper.find(".k-grid-header .k-header").removeClass("sort-highlight");

    if (sortedField == null && isInitialRender == 1) {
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
    if (grid && grid.wrapper) {
        grid.wrapper.on("click", ".k-grid-header th", function () {
            let columnName = $(this).data("field");
            highlightSortedColumn(grid, columnName, 1);
            storeGridSortState(grid, grid.wrapper.attr('id'));
        });
    }
}















