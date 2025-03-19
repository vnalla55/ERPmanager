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
        hideLoader();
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
function GridColumnWidthSave(e) {
    var grid = e.sender;
    var column = e.column;
    var newWidth = e.newWidth;

    var arr = new Array();
    var allColumns = new Array();

    var data = {};
    let obj = column;
    data.ColumnName = obj.field;
    data.DisplayName = obj.title;
    data.IsVisible = true;
    data.ColumnWidth = (obj.field === obj.field) ? newWidth : obj.width;
    arr.push(data);

    grid.columns.forEach(function (col) {
        let colData = {};
        colData.ColumnName = col.field;
        colData.DisplayName = col.title;
        colData.IsVisible = col.hidden ? false : true;

        colData.ColumnWidth = parseInt(col.width) || 100;  

        allColumns.push(colData);
    });

    var gridName = grid.element.attr("id");
    if (gridName.toLowerCase().endsWith("grid")) {
        gridName = gridName.slice(0, gridName.length - 4); 
    }

    if (arr.length > 0) {
        var _url = '/Common/SaveGridColumnWidth';
        $.ajax({
            url: _url,
            type: "POST",
            data: {
                columnList: arr,
                allColumns: allColumns,
                gridName: gridName
            },
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success("Grid Column saved successfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}










