
$(document).ready(function () {

    toggleSupervisorField(); //Ensuring Supervisor field is Enabled/Disabled initially on the base of initial EmployeeId;

    if ($('#Id').val() != undefined && $('#Id').val() != '00000000-0000-0000-0000-000000000000')
        TotalHourCalculation();


    $("#EmployeeId").change(function () {
        var empId = $(this).val();
        var isDisabled = !empId;
        $("#SupervisorName").prop("disabled", isDisabled);
        var _url = '/TimeOffRequest/GetReasonsByEmployeeId';
        $.ajax({
            url: _url,
            type: 'Get',
            dataType: 'json',
            data: { employeeId: empId },
            success: function (res) {
                $('#SupervisorName').val('');
                if (res != undefined && res.Code == "200" && res.Data != null) {
                    $('#SupervisorName').val(res.Data.Supervisor);
                    $("#ReasonId").empty();
                    $("#ReasonId").append("<option value>-- Select --</option>");
                    if (res.Data.ListOfReason.length > 0) {
                        for (var i = 0; i < res.Data.ListOfReason.length; i++) {
                            $("#ReasonId").append("<option value='" + res.Data.ListOfReason[i].Value + "'>" + res.Data.ListOfReason[i].Text + "</option>");
                        }
                    }
                }
                else {
                    toastr.info(res.Message, "Info");
                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    $(document).on("submit", "#formTimeOffRequest", function (e) {
        TimeOffRequestValidation();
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
                    window.location.href = "/TimeOffRequest/Index";
                    toastr.success(res.Message, "Success");
                }
                else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });


    $('#dtpEndDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });

    $('#dtpStartDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });

    //after $('#dtpStartDate').datetimepicker({})) intitialization This Code else edit time calling
    $('#dtpStartDate').on('dp.change', function (e) {
        var startDate = $("#StartDate").val();
        var endDate = $("#EndDate").val();
        if (startDate == '') {
            return false;
        }
        var sdate = new Date(startDate);
        var edate = new Date(endDate);
        if (sdate > edate) {
            toastr.info('Start Date should be before End Date', 'Validation');
            $("#StartDate").val('');
            $("#tblTimeOffRequestDetail tbody").html('');

            var html = "<tr><th colspan='4' class='text-right'>Total Hours: <span class='totalHours'>0 Hours 0 Minutes</span></th></tr>";
            $('#tblTimeOffRequestDetail tbody').append(html);
            return false;
        }
        GetStartDateAndEndDateDates(startDate, endDate);
    });

    //after $('#dtpStartDate').datetimepicker({})) intitialization This Code else edit time calling
    $('#dtpEndDate').on('dp.change', function (e) {

        var startDate = $("#StartDate").val();
        var endDate = $("#EndDate").val();
        if (startDate == '' || endDate == '') {
            return false;
        }

        var sdate = new Date(startDate);
        var edate = new Date(endDate);
        if (edate < sdate) {
            toastr.info('End Date should be after Start Date', 'Validation');
            $("#EndDate").val('');
            $("#tblTimeOffRequestDetail tbody").html('');

            var html = "<tr><th colspan='4' class='text-right'>Total Hours: <span class='totalHours'>0 Hours 0 Minutes</span></th></tr>";
            $('#tblTimeOffRequestDetail tbody').append(html);
            return false;
        }
        GetStartDateAndEndDateDates(startDate, endDate);
        //var _url = '/TimeOffRequest/GetStartDateAndEndDateDates';
        //$.ajax({
        //    url: _url,
        //    type: 'POST',
        //    dataType: 'html',
        //    data: { startDate: startDate, endDate: endDate },
        //    success: function (res) {
        //        //$("#tblTimeOffRequestDetail tbody tr.tr-data").html('');
        //        $("#tblTimeOffRequestDetail tbody").html('');

        //        var html = "<tr><th colspan='4' class='text-right'>Total Hours: <span class='totalHours'>0 Hours 0 Minutes</span></th></tr>";
        //        $('#tblTimeOffRequestDetail tbody').append(res);
        //        $('#tblTimeOffRequestDetail tbody').append(html);

        //        var totalDays = $("#tblTimeOffRequestDetail tbody tr.tr-data").length;
        //        $('.totalDays').text(totalDays);

        //        $('.txtStartTime').datetimepicker({
        //            useCurrent: false,
        //            format: "hh:mm A"
        //        }).on('dp.change', function () {
        //            StartTimePicValidation(this);
        //        });

        //        $('.txtEndTime').datetimepicker({
        //            useCurrent: false,
        //            format: "hh:mm A"
        //        }).on('dp.change', function () {
        //            EndTimePicValidation(this);
        //        });

        //        $('.StarttimePicker').datetimepicker({
        //            useCurrent: false,
        //            format: "hh:mm A"
        //        }).on('dp.change', function () {
        //            StartTimePicValidation(this);
        //        });

        //        $('.EndtimePicker').datetimepicker({
        //            useCurrent: false,
        //            format: "hh:mm A"
        //        }).on('dp.change', function () {
        //            EndTimePicValidation(this);
        //        });

        //    },
        //    error: function (jqXHR) {
        //    },
        //    complete: function (jqXHR, status) {
        //    }
        //});

    });


    //Time Picker TextBox Show
    $('.txtStartTime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A",
        defaultDate: new Date().setHours(9, 0)
    }).on('dp.change', function () {
        StartTimePicValidation(this);
    });

    $('.txtEndTime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A",
        defaultDate: new Date().setHours(17, 0)
    }).on('dp.change', function () {
        EndTimePicValidation(this);
    });


    $('.StarttimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A",
        defaultDate: new Date().setHours(9, 0)
    }).on('dp.change', function () {
        StartTimePicValidation(this);
    });

    $('.EndtimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A",
        defaultDate: new Date().setHours(17, 0)
    }).on('dp.change', function () {
        EndTimePicValidation(this);
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#TimeOffRequestGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("EmployeeName");
        }
        else {
            grid.hideColumn("EmployeeName");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("End Date", ColumnName)) {
            grid.showColumn("EndDate");
        }
        else {
            grid.hideColumn("EndDate");
        }
        if (findValueInArray("Duration", ColumnName)) {
            grid.showColumn("Duration");
        }
        else {
            grid.hideColumn("Duration");
        }
        if (findValueInArray("Time Off Type", ColumnName)) {
            grid.showColumn("TimeOffType");
        }
        else {
            grid.hideColumn("TimeOffType");
        }
        if (findValueInArray("Submitted On", ColumnName)) {
            grid.showColumn("SubmittedOn");
        }
        else {
            grid.hideColumn("SubmittedOn");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#TimeOffRequestGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

});

function toggleSupervisorField() {
    var empId = $("#EmployeeId").val();
    var isDisabled = !empId; 
    $("#SupervisorName").prop("disabled", isDisabled);  
}
function gridLoadHideColumn() {
    var _url = '/TimeOffRequest/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#TimeOffRequestGrid").data("kendoGrid");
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
                newOrder.unshift({ ColumnName: 'Select' });
                var grid = $("#TimeOffRequestGrid").data("kendoGrid");

                if (grid != undefined) {
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
                        $(grid.columns).each(function () {
                            if (this.field === "Select" || this.title === "Select") {
                                grid.reorderColumn(0, this); // Move "select" to index 0
                            } else {
                                if (this.field === field.ColumnName) {
                                    grid.reorderColumn(i, this);
                                }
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

    var grid = $("#TimeOffRequestGrid").data("kendoGrid");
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
        var _url = '/TimeOffRequest/SaveGridColumnDynamic';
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

function GetStartDateAndEndDateDates(startDate, endDate) {
    var _url = '/TimeOffRequest/GetStartDateAndEndDateDates';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'html',
        data: { startDate: startDate, endDate: endDate },
        success: function (res) {
            //$("#tblTimeOffRequestDetail tbody tr.tr-data").html('');
            $("#tblTimeOffRequestDetail tbody").html('');

            var html = "<tr><th colspan='4' class='text-right'>Total Hours: <span class='totalHours'>0 Hours 0 Minutes</span></th></tr>";
            $('#tblTimeOffRequestDetail tbody').append(res);
            $('#tblTimeOffRequestDetail tbody').append(html);

            var totalDays = $("#tblTimeOffRequestDetail tbody tr.tr-data").length;
            $('.totalDays').text(totalDays);

            $('.txtStartTime').datetimepicker({
                useCurrent: false,
                format: "hh:mm A",
                defaultDate: new Date().setHours(9, 0)
            }).on('dp.change', function () {
                StartTimePicValidation(this);
            });

            $('.txtEndTime').datetimepicker({
                useCurrent: false,
                format: "hh:mm A",
                defaultDate: new Date().setHours(17, 0)

            }).on('dp.change', function () {
                EndTimePicValidation(this);
            });

            $('.StarttimePicker').datetimepicker({
                useCurrent: false,
                format: "hh:mm A",
                defaultDate: new Date().setHours(0, 0)
            }).on('dp.change', function () {
                StartTimePicValidation(this);
            });

            $('.EndtimePicker').datetimepicker({
                useCurrent: false,
                format: "hh:mm A",
                defaultDate: new Date().setHours(0, 0)
            }).on('dp.change', function () {
                EndTimePicValidation(this);
            });

            TotalHourCalculation();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


function ReadParamTransport() {
    var SearchText = document.getElementById('SearchTextTOR').value;
    var fromTime = $(".FromTime").val();
    var toTime = $(".ToTime").val();
    return {
        SearchText: SearchText,
        FromTime: fromTime,
        ToTime:toTime,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function TimeOffRequestApprovedStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/TimeOffRequest/TimeOffRequestApprovedStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function StartTimePicValidation(that) {
    var start = $(that).closest('tr').find('.txtStartTime').val();
    var end = $(that).closest('tr').find('.txtEndTime').val();
    s = convertTime12to24TOR(start).split(':');
    e = convertTime12to24TOR(end).split(':');
    var hour = 0;
    var min = 0;
    var hour = e[0] - s[0];
    var min = e[1] - s[1];

    if ((convertTime12to24TOR(start) <= convertTime12to24TOR(end)) || end == "") {
        if (isNaN(min) || min < 0) {
            min = 0;
        }
        if (isNaN(hour) || hour < 0) {
            hour = 0;
        }
        if (hour != undefined && hour != NaN && min != undefined && min != NaN) {
            $(that).closest('tr').find('.txtSubTotal').text(parseInt(hour) + ' Hours ' + parseInt(min) + ' Minutes');
            $(that).closest('tr').find('.subTotalHour').val(parseInt(hour))
            $(that).closest('tr').find('.subTotalMinute').val(parseInt(min))
            TotalHourCalculation();
        }
        else if (hour != undefined && hour != NaN) {
            $(that).closest('tr').find('.txtSubTotal').text(parseInt(hour) + ' Hours ');
            $(that).closest('tr').find('.subTotalHour').val(parseInt(hour))
            TotalHourCalculation();
        }
    }
    else if ($(that).closest('tr').find('.txtEndTime').val() != '') {
        toastr.info("Please select valid start time!", "Validation");
        $(that).closest('tr').find('.startTime').val('');
        $(that).closest('tr').find('.txtSubTotal').text('');
        $(that).closest('tr').find('.subTotalHour').val(0);
        $(that).closest('tr').find('.subTotalMinute').val(0);
        TotalHourCalculation();
        return false;
    }
}

function EndTimePicValidation(that) {
    var start = $(that).closest('tr').find('.txtStartTime').val();
    var end = $(that).closest('tr').find('.txtEndTime').val();
    s = convertTime12to24TOR(start).split(':');
    e = convertTime12to24TOR(end).split(':');
    var hour = 0;
    var min = 0;
    var hour = e[0] - s[0];
    var min = e[1] - s[1];
    if (isNaN(min) || min < 0) {
        min = 0;
    }
    if (isNaN(hour) || hour < 0) {
        hour = 0;
    }
    if ((convertTime12to24TOR(start) <= convertTime12to24TOR(end)) || end == "") {
        if (hour != undefined && hour != NaN && min != undefined && min != NaN) {
            $(that).closest('tr').find('.txtSubTotal').text(parseInt(hour) + ' Hours ' + parseInt(min) + ' Minutes');
            $(that).closest('tr').find('.subTotalHour').val(parseInt(hour))
            $(that).closest('tr').find('.subTotalMinute').val(parseInt(min))
            TotalHourCalculation();
        }
        else if (hour != undefined && hour != NaN) {
            $(that).closest('tr').find('.txtSubTotal').text(parseInt(hour) + ' Hours ');
            $(that).closest('tr').find('.subTotalHour').val(parseInt(hour))
            TotalHourCalculation();
        }
    }
    else {
        toastr.info("End time cannot be greater than 12:00 AM or less than start time!", "Validation");
        $(that).closest('tr').find('.txtEndTime').val('');
        $(that).closest('tr').find('.txtSubTotal').text('');
        $(that).closest('tr').find('.subTotalHour').val(0);
        $(that).closest('tr').find('.subTotalMinute').val(0);
        TotalHourCalculation();
        return false;
    }

}

function convertTime12to24TOR(time12h) {
    const [time, modifier] = time12h.split(' ');

    let [hours, minutes] = time.split(':');

    if (hours === '12') {
        hours = '00';
    }

    if (modifier === 'PM') {
        hours = parseInt(hours, 10) + 12;
    }

    return `${hours}:${minutes}`;
}


function TotalHourCalculation() {
    var tothour = 0;
    var totmin = 0;
    var tothours = '';
    $("#tblTimeOffRequestDetail tr.tr-data").each(function () {
        tothour += parseInt($(this).closest('tr').find('.subTotalHour').val());
        totmin += parseInt($(this).closest('tr').find('.subTotalMinute').val());
    });
    if (totmin > 59) {
        tothour += parseInt(totmin / 60);
        totmin = parseInt(totmin % 60);
    }
    $('#TotalHours').val((parseFloat(tothour) + parseFloat(totmin) / 60).toFixed(2));
    tothours = tothour + ' Hours ' + totmin + ' Minutes';
    $('.totalHours').text(tothours);
    $('#Duration').val(tothours);
}

function TimeOffRequestValidation() {
    jQuery.validator.addClassRules('txtStartTime', {
        required: true
    });
    jQuery.validator.addClassRules('txtEndTime', {
        required: true
    });

    $("#formTimeOffRequest").validate({
        rules: {
            EmployeeId: { required: true },
            StartDate: { required: true },
            EndDate: { required: true },
            ReasonId: { required: true }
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


////function TimeOffRequestApprove(Id) {
////    if (!confirm('Are you sure, you want to Approve ?')) {
////        return;
////    }
////    else {
////        $("#modal-common").modal('show');
////        $("#id").val(Id);
////        $("#statusCode").val(2);
////        $("#lblReason").text("Approve Reason ")
////        $("#modal-common .modal-title").text("Approve Reason");
////        return;
////    }
////    var statuscode = 2;
////    var _url = '/TimeOffRequest/TimeOffRequestApproveReject';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { id: Id, status: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                $('#TimeOffRequestGrid').data('kendoGrid').dataSource.read();
////                toastr.success(res.Message, "Success");
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}

////function TimeOffRequestReject(Id) {
////    if (!confirm('Are you sure, you want to Reject ?')) {
////        return;
////    }
////    else {
////        $("#modal-common").modal('show');
////        $("#id").val(Id);
////        $("#statusCode").val(3);
////        return;
////    }
////    var statuscode = 3;
////    var _url = '/TimeOffRequest/TimeOffRequestApproveReject';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { id: Id, status: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                $('#TimeOffRequestGrid').data('kendoGrid').dataSource.read();
////                toastr.success(res.Message, "Success");
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}


function deleteTimeOffRequest(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/TimeOffRequest/Delete?id=" + id;
        $.ajax({
            url: _url,
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                    $('#TimeOffRequestGrid').data('kendoGrid').dataSource.read();
                }
                else {
                    toastr.error(res.Message, "Error");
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


function SearchTimeOffRequest() {
    if (document.getElementById('SearchTextTOR').value != null && document.getElementById('SearchTextTOR').value.trim() != '') {
        $("#TimeOffRequestGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchTextTOR").keypress(function (event) {
    if (event.which == 13) {
        SearchTimeOffRequest();
    }
});

function ClearSearchTimeOffRequest() {
    $("#SearchTextTOR").val('');
    ClearAllFilters("TimeOffRequestGrid");
}

function ClearAllFilters(gridName) {
    $(".FromTime").val('');
    $(".ToTime").val('');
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



function TimeOffRequestEmployeeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/TimeOffRequest/TimeOffRequestEmployeeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function TimeOffRequestTimeOffTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/TimeOffRequest/TimeOffRequestTimeOffTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function DurationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    $(".k-filter-help-text").remove();
    $(".k-filter-menu-container input:text").remove();

    //element.empty();
    $(".k-filter-menu-container").html('<div class="input-group w-auto"><div class="col-md-2 mt-2"><span>From:</span></div><input type="text" class="form-control FromTime" placeholder="hh:mm" maxlength="5" autocomplete="off"></div><div class="input-group w-auto mt-1"><div class="col-md-2 mt-2"><span>To:</span></div><input type="text" class="form-control ToTime" placeholder="hh:mm" maxlength="5" autocomplete="off"></div><div class="k-action-buttons"><button type="submit" title="Filter" class="k-button k-primary">Filter</button><button type="reset" title="Clear" class="k-button" onclick="ClearDuration();" >Clear</button></div>');

    $('.FromTime,.ToTime').mask('00:00', {
        placeholder: "hh:mm"
    });
}

function ClearDuration() {
    $(".FromTime").val('');
    $(".ToTime").val('');
}

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#TimeOffRequestGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/TimeOffRequest/TimeOffRequestApproveReject',
                    data: { tIdS: idSArr, status: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            CommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            CommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Time Off Request.", "Validation");
    }
}


// SuperAdmin only Grid approve /reject
function ApproveOrReject(JobTicketId, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/TimeOffRequest/TimeOffRequestApproveReject',
                data: { tIdS: JobTicketId, status: status },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(JobTicketId);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/TimeOffRequest/TimeOffRequestApproveReject',
        data: { tIdS: IdS, status: status, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#TimeOffRequestGrid').data('kendoGrid').dataSource.read();
}