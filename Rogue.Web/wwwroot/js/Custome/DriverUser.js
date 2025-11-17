
function SearchDriverUserGrid() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#DriverUserGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#DriverUserGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Driver Name", ColumnName)) {
            grid.showColumn("DriverName");
        }
        else {
            grid.hideColumn("DriverName");
        }
        if (findValueInArray("Supervisor Name", ColumnName)) {
            grid.showColumn("Supervisor");
        }
        else {
            grid.hideColumn("Supervisor");
        }
        if (findValueInArray("Assigned User", ColumnName)) {
            grid.showColumn("AssignToName");
        }
        else {
            grid.hideColumn("AssignToName");
        }
        if (findValueInArray("Employee Title", ColumnName)) {
            grid.showColumn("EmployeeTitle");
        }
        else {
            grid.hideColumn("EmployeeTitle");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("Status");
        }
        else {
            grid.hideColumn("Status");
        }
    });
    gridLoadHideColumn();
});

function gridLoadHideColumn() {
    var _url = '/DriverUser/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#DriverUserGrid").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#DriverUserGrid").data("kendoGrid");

                if (grid != undefined) {
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}


function gridSaveColumn() {

    var grid = $("#DriverUserGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'Id') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'Id') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
    //    }
    //}

    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/DriverUser/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columname").selectpicker({
    liveSearch: true
});

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchDriverUserGrid();
    }
});


function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("DriverUserGrid");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}


function StatusFilterList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/EmployeeUser/UserStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

//function GetEmployeeDetails(Id) {
//    var _url = '/EmployeeUser/GetEmployeeDetails';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        data: { id: Id },
//        success: function (result) {
//            $("#EmployeeDetails").modal('show');
//            $("#EmployeeDetails .modal-title").html("Employee Details");
//            $("#EmployeeDetails .modal-body").html(result);
//        },
//        error: function (jqXHR) {
//        },
//        complete: function (jqXHR, status) {
//        }
//    });
//}

function EditDriverUser(id) {
    window.location.href = "/User/Edit?Id=" + id + "&location=driveruser";
}



function DriverListDriverNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DriverUser/DriverListDriverNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function DriverListSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DriverUser/DriverListSupervisorFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function DriverListAssignedUserFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DriverUser/DriverListAssignedUserFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function DriverListEmployeeTitleFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DriverUser/DriverListEmployeeTitleFilter"
            }
        },
        optionLabel: "--Select--"
    });
}