
function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPaySchedule();
    }
});
function SearchPaySchedule() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#PayScheduleGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("PayScheduleGrid");
}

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

function deletePaySchedule(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/PaySchedule/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#PayScheduleGrid').data('kendoGrid').dataSource.read();
                } else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function Edit(Id) {
    window.location.href = '/PaySchedule/Edit?Id=' + Id;
}

function DetailView(Id) {
    window.location.href = '/PaySchedule/DetailView?Id=' + Id;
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

function PayScheduleValidation() {
    $("#formPaySchedule").validate({
        rules: {
            PayScheduleName: { required: true, maxlength: 250 },
            PayFrequency: { required: true },
            BeginningNextPayPeriodDate: { required: true },
            PayrollEndDate: { required: true },
            NextPaydayDate: { required: true },
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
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
    $(document).on("submit", "#formPaySchedule", function (e) {
        PayScheduleValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/PaySchedule/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });
    $('#datetimepickerBeginningNextPayPeriodDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });

    $('#datetimepickerBeginningNextPayPeriodDate').on('dp.change', function (e) {
        var date = new Date($("#BeginningNextPayPeriodDate").val());
        if (isNaN(Date.parse(date))) {
            $('#PayrollEndDate').val('');
            $('#NextPaydayDate').val('');
            $("#datetimepickerPaySchedule").datetimepicker("destroy");
            $('#datetimepickerPaySchedule').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY',
                widgetPositioning: {
                    horizontal: 'auto',
                    vertical: 'bottom'
                }
            });
            $("#datetimepickerPaySchedule").datetimepicker("refresh");
            return;
        }
        var days = $("#PayFrequency option:selected").text();
        if (days == "Weekly") {
            days = 6
        }
        else if (days == "Bi-Weekly") {
            days = 13
        }
        else {
            days = 0
        }
        date.setDate(date.getDate() + parseInt(days));
        var date1 = (date.getMonth() + 1) + "/" + date.getDate() + "/" + date.getFullYear();
        $("#PayrollEndDate").val(date1);

        //Disable Next Payday
        var nextpaydaydate = (date.getMonth() + 1) + "/" + (date.getDate() + 1) + "/" + date.getFullYear();
        var dateToday = new Date(nextpaydaydate);

        $("#datetimepickerPaySchedule").datetimepicker("destroy");
        $('#datetimepickerPaySchedule').datetimepicker({
            useCurrent: false,
            format: 'MM/DD/YYYY',
            minDate: dateToday,
            widgetPositioning: {
                horizontal: 'auto',
                vertical: 'bottom'
            }
        });
        $("#datetimepickerPaySchedule").datetimepicker("refresh");
    })

    $('#datetimepickerPayrollEndDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });

    $('#datetimepickerPaySchedule').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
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


    $(document).on("change", "#PayFrequency", function (e) {
        if ($('#PayFrequency').val() == '' || $('#PayFrequency').val() == undefined) {
            $('#PayrollEndDate').val('');
            $("#datetimepickerPaySchedule").datetimepicker("destroy");
            $('#datetimepickerPaySchedule').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY',
                widgetPositioning: {
                    horizontal: 'auto',
                    vertical: 'bottom'
                }
            });
            $("#datetimepickerPaySchedule").datetimepicker("refresh");

            return;
        }
        $('#NextPaydayDate').val('');
        $('#datetimepickerBeginningNextPayPeriodDate').trigger('dp.change');
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#PayScheduleGrid").data("kendoGrid");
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
        if (findValueInArray("Default", ColumnName)) {
            grid.showColumn("Default");
        }
        else {
            grid.hideColumn("Default");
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
    var _url = '/PaySchedule/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#PayScheduleGrid").data("kendoGrid");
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
                var grid = $("#PayScheduleGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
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

    var grid = $("#PayScheduleGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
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

    if (arr.length > 0) {
        var _url = '/PaySchedule/SaveGridColumnDynamic';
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


function PaySchedulerNameFilter(element) {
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