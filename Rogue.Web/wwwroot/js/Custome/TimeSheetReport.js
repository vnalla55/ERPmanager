$('#parentHorizontalTab').easyResponsiveTabs({
    type: 'default', //Types: default, vertical, accordion
    width: 'auto', //auto or any width like 600px
    fit: true, // 100% fit in a container
    tabidentify: 'hor_1', // The tab groups identifier
    activate: function (event) { // Callback function if tab is switched
        var $tab = $(this);
        var $info = $('#nested-tabInfo');
        var $name = $('span', $info);
        $name.text($tab.text());
        $info.show();
    }
});

function accountLinkTemplate(data) {
    var template = "";
    if (data.PayScheduleId != null) {
        template = "<a href='TimeSheetReport/TimeSheetDetail?PayScheduleName=" + data.PayScheduleName + "&PayScheduleId=" + data.PayScheduleId + "&IsWithPay=true#parentHorizontalTab1' class='k-button k-button-icontext' title='With Pay' >Timesheet - With Pay</a>  <a href='TimeSheetReport/TimeSheetDetail?PayScheduleName=" + data.PayScheduleName + "&PayScheduleId=" + data.PayScheduleId + "&IsWithPay=false#parentHorizontalTab2' class='k-button k-button-icontext' title='Without Pay' >Timesheet - Without Pay</a>";
    }
    return template;
}


function calculateRegPay(data) {
    return "$ " + parseFloat(((data.RegularBilliableHours + data.RegularUnBilliableHours) * data.RegularRate)).toFixed(2);
}

function calculateOTPay(data) {
    return "$ " + parseFloat(((data.OvertimeBilliableHours + data.OvertimeUnBilliableHours) * data.OvertimeRate)).toFixed(2);
}

function calculateTotalRegHours(data) {
    return parseFloat(data.RegularBilliableHours + data.RegularUnBilliableHours).toFixed(2);
}

function calculateTotalOTHours(data) {
    return parseFloat(data.OvertimeBilliableHours + data.OvertimeUnBilliableHours).toFixed(2);
}

function calculateTotalpay(data) {
    return "$ " + parseFloat(((data.RegularBilliableHours + data.RegularUnBilliableHours) * data.RegularRate) + ((data.OvertimeBilliableHours + data.OvertimeUnBilliableHours) * data.OvertimeRate) + (data.PTOHours * data.RegularRate) + data.PerDiemTotal + data.MileageTotal).toFixed(2);
}

function calculateTotalHours(data) {
    return parseFloat(data.RegularBilliableHours + data.RegularUnBilliableHours + data.OvertimeBilliableHours + data.OvertimeUnBilliableHours + data.PTOHours).toFixed(2);
}

function calculatePTOTotalpay(data) {
    return "$ " + parseFloat(data.PTOHours * data.RegularRate).toFixed(2);
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchTimesheetPayrollReport() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#TimesheetPayrollReportGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchTimesheetPayrollReport();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("TimesheetPayrollReportGrid");
}

function ReadParamTransportWithPay() {
    //var SearchText = document.getElementById('SerchTextWithPay').value;
    var PayRollPeriodId = document.getElementById('PayRollPeriodId').value;
    var Date = document.getElementById('Date').value;
    var UserTypeId = document.getElementById('UserTypeId').value;

    return {
        SearchText: "",
        PayRollPeriodId: PayRollPeriodId,
        Date: Date,
        UserTypeId: UserTypeId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportWithoutPay() {
    //var SearchText = document.getElementById('SerchTextWithPay').value;
    var PayRollPeriodId = document.getElementById('PayRollPeriodId').value;
    var Date = document.getElementById('Date').value;
    var UserTypeId = document.getElementById('UserTypeId').value;

    return {
        SearchText: "",
        PayRollPeriodId: PayRollPeriodId,
        Date: Date,
        UserTypeId: UserTypeId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function btnSearchReport() {
    if (document.getElementById('PayRollPeriodId').value != null || document.getElementById('Date').value != null || document.getElementById('UserTypeId').value != null) {
        $("#WithPayListGrid").data("kendoGrid").dataSource.page(1);
        $("#WithoutPayListGrid").data("kendoGrid").dataSource.page(1);
    }
}


//function SearchWithPay() {
//    if (document.getElementById('SerchTextWithPay').value != null && document.getElementById('SerchTextWithPay').value.trim() != '') {
//        $("#WithPayListGrid").data("kendoGrid").dataSource.page(1);
//    }
//}

//$("#SerchTextWithPay").keypress(function (event) {
//    if (event.which == 13) {
//        SearchWithPay();
//    }
//});

//function ClearSearchWithPay() {
//    $("#SerchTextWithPay").val('');
//    ClearAllFilters("WithPayListGrid");
//}

function DefaultStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PaySchedule/DefaultStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function FrequencyStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PaySchedule/FrequencyStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function EmployeePayRollTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/TimeSheetReport/PayRollTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        //$("#" + gridName).data("kendoGrid").dataSource.read();
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}

function GetEmployeeAssigend(Id) {
    var _url = '/PaySchedule/GetEmployeeAssigend';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id },
        success: function (result) {
            $("#EmployeeAssigend").modal('show');
            $("#EmployeeAssigend .modal-title").html("Employee Assigned");
            $("#EmployeeAssigend .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

$(document).ready(function () {
    $(function () {
        $('#datetimepicker1').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });


    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });


    $(document).on("change", "#columname", function (e) {
        var grid = $("#TimesheetPayrollReportGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Pay Schedule Name", ColumnName)) {
            grid.showColumn("PayScheduleName");
        }
        else {
            grid.hideColumn("PayScheduleName");
        }
        if (findValueInArray("Frequency", ColumnName)) {
            grid.showColumn("PayFrequencyName");
        }
        else {
            grid.hideColumn("PayFrequencyName");
        }
        if (findValueInArray("Beginning of Pay Period", ColumnName)) {
            grid.showColumn("BeginningNextPayPeriodDate");
        }
        else {
            grid.hideColumn("BeginningNextPayPeriodDate");
        }
        if (findValueInArray("Current Pay Schedule Start Date", ColumnName)) {
            grid.showColumn("CurrentPayScheduleStartDate");
        }
        else {
            grid.hideColumn("CurrentPayScheduleStartDate");
        }
        if (findValueInArray("Current Pay Schedule End Date", ColumnName)) {
            grid.showColumn("CurrentPayScheduleEndDate");
        }
        else {
            grid.hideColumn("CurrentPayScheduleEndDate");
        }
        if (findValueInArray("Current Pay Schedule Payday Date", ColumnName)) {
            grid.showColumn("CurrentPaySchedulePaydayDate");
        }
        else {
            grid.hideColumn("CurrentPaySchedulePaydayDate");
        }
        if (findValueInArray("Employee Assigned", ColumnName)) {
            grid.showColumn("EmployeeAssigned");
        }
        else {
            grid.hideColumn("EmployeeAssigned");
        }
    });
    gridLoadHideColumn();
});

function gridLoadHideColumn() {
    var _url = '/TimeSheetReport/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#TimesheetPayrollReportGrid").data("kendoGrid");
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
                var grid = $("#TimesheetPayrollReportGrid").data("kendoGrid");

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

    var grid = $("#TimesheetPayrollReportGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'PayScheduleId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'PayScheduleId') {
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
        var _url = '/TimeSheetReport/SaveGridColumnDynamic';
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

function TimesheetReportPaySchedulerNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/TimeSheetReport/TimesheetReportPaySchedulerNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}