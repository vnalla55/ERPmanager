function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    var dueDateStart = document.getElementById('FromDate').value;
    var dueDateEnd = document.getElementById('ToDate').value;
    return {
        SearchText: SearchText,
        FromDate: dueDateStart,
        ToDate: dueDateEnd,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function getCurrentField1() {
    var grid = $('#ClockInClockOutGrid').data('kendoGrid');
    var griddata = grid.dataSource.data();
    var totalAmount = 0;
    var hour = 0;
    var minute = 0;
    var second = 0;
    griddata.forEach(function (item, index) {
        var splitTime1 = item.TotalHours.split(':');
        hour = hour + parseInt(splitTime1[0]);
        minute = minute + parseInt(splitTime1[1]);
        hour = hour + parseInt(minute / 60);
        minute = minute % 60;
        //second = second + parseInt(splitTime1[2]);
        //minute = minute + second / 60;
        //second = second % 60;
        totalAmount = hour.toFixed(0) + ' Hours ' + minute.toFixed(0) + ' mins '; // + second.toFixed(2) + ' seconds';
    });
    //console.log(totalAmount);
    return totalAmount;
}

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ClockInClockOut/StatusFilters"
            }
        },
        optionLabel: "--Select--"
    });
}

const convertTime12to24 = (time12h) => {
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

$(document).ready(function () {

    toggleSupervisorField();
    //Time Picker ICON Click Show

    //var firstOpen = true;
    //var time;
    ////$('#StarttimePicker').datetimepicker({
    ////    useCurrent: false,
    ////    format: "hh:mm A"
    ////}).on('dp.change', function () {
    ////    CStartTimePic();
    ////    //if (firstOpen) {
    ////    //    time = moment().startOf('day');
    ////    //    firstOpen = false;
    ////    //} else {
    ////    //    time = "09:00 AM"
    ////    //}
    ////    //$(this).data('DateTimePicker').date(time);
    ////});

    ////$('#EndtimePicker').datetimepicker({
    ////    useCurrent: false,
    ////    format: "hh:mm A"
    ////}).on('dp.change', function () {
    ////    CEndTimePic(); 
    ////});

    //////Break Time Picker ICON Click Show

    ////$('#BreakStarttimePicker').datetimepicker({
    ////    useCurrent: false,
    ////    format: "hh:mm A"
    ////}).on('dp.change', function () {
    ////    CBreakStartTimePic();
    ////    //if (firstOpen) {
    ////    //    time = moment().startOf('day');
    ////    //    firstOpen = false;
    ////    //} else {
    ////    //    time = "01:00 PM"
    ////    //}
    ////    //$(this).data('DateTimePicker').date(time);
    ////});

    ////$('#BreakEndtimePicker').datetimepicker({
    ////    useCurrent: false,
    ////    format: "hh:mm A"
    ////}).on('dp.change', function () {
    //    CBreakEndTimePic();
    //});

    // ICON click show

    $('#StarttimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CStartTimePic();
    });

    $('#EndtimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CStartTimePic();
    });


    //Time Picker TextBox Show
    $('.startTime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CStartTimePic();
    });

    $('.endTime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CEndTimePic();
    });

    //Break Time Picker ICON Show
    $('#BreakStarttimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CBreakStartTimePic();
    });

    $('#BreakEndtimePicker').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CBreakEndTimePic();
    });

    //Break Time Picker TextBox Show
    $('.brkstrttime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CBreakStartTimePic();
    });

    $('.brkendtime').datetimepicker({
        useCurrent: false,
        format: "hh:mm A"
    }).on('dp.change', function () {
        CBreakEndTimePic();
    });

    $("#myexport").click(function () {
        var grid = $("#ClockInClockOutGrid").data("kendoGrid");
        grid.columns[10].hidden = true;
        grid.columns[11].hidden = true;
        grid.saveAsExcel();
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(document).on("submit", "#formClockInClockOut", function (e) {
        //var start = $(".startTime").val();
        //var end = $(".endTime").val();
        //if (((convertTime12to24(start) <= convertTime12to24(end)) || end == '') == false) {
        //    toastr.info("Please select valid end time!.", "Validation");
        //    return false;
        //} else if (start != "" && end == '') {
        //    toastr.info("Please select end time!.", "Validation");
        //    return false;
        //}

        var breakstart = $("#BreakStartTime").val();
        var breakend = $("#BreakEndTime").val();
        if (breakstart != "" && breakend == "") {
                toastr.info("Please select break end time!.", "Validation");
                return false;
        }

        ClockInClockOutValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/ClockInClockOut/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

    $(document).on("change", "#EmployeeId", function (e) {
        $("#SupervisorName").val('');
        toggleSupervisorField();
        var _url = '/ClockInClockOut/FillSupervisorName?empId=' + $("#EmployeeId").val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#SupervisorName").val(response.Data);
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    function toggleSupervisorField() {

        if ($("#EmployeeId").val() == '' || $("#EmployeeId").val() == undefined) {
            $("#SupervisorName").prop("disabled", true);
        } else {
            $("#SupervisorName").prop("disabled", false);
        }
    }

    //////var hasstartFired = false;
    ////$(document).on("blur", ".startTime", function (e) {
    ////    //if (!hasstartFired) {
    ////    //    hasstartFired = true;

    ////    //}
    ////});

    //////var hasendFired = false;
    ////$(document).on("blur", ".endTime", function (e) {
    ////    //if (!hasendFired) {
    ////    //    hasendFired = true;

    ////    //}
    ////});

    //////var hasbsFired = false;
    ////$(document).on("blur", "#BreakStartTime", function (e) {
    ////    //if (!hasbsFired) {
    ////    //    hasbsFired = true;

    ////    //}
    ////});

    //////var hasbeFired = false;
    ////$(document).on("blur", "#BreakEndTime", function (e) {
    //    //if (!hasbeFired) {
    //    //    hasbeFired = true;

    //    //}
    //});

    if ($('.EmpId').val() != "00000000-0000-0000-0000-000000000000" && $('.EmpId').val() != undefined) {
        $('#EmployeeId').trigger("change");
    }

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#ClockInClockOutGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("JobDate");
        }
        else {
            grid.hideColumn("JobDate");
        }
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("EmployeeName");
        }
        else {
            grid.hideColumn("EmployeeName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Start Time", ColumnName)) {
            grid.showColumn("StartTime");
        }
        else {
            grid.hideColumn("StartTime");
        }
        if (findValueInArray("Break Start Time", ColumnName)) {
            grid.showColumn("BreakStartTime");
        }
        else {
            grid.hideColumn("BreakStartTime");
        }
        if (findValueInArray("Break End Time", ColumnName)) {
            grid.showColumn("BreakEndTime");
        }
        else {
            grid.hideColumn("BreakEndTime");
        }
        if (findValueInArray("End Time", ColumnName)) {
            grid.showColumn("EndTime");
        }
        else {
            grid.hideColumn("EndTime");
        }
        if (findValueInArray("Total Hours", ColumnName)) {
            grid.showColumn("TotalHours");
        }
        else {
            grid.hideColumn("TotalHours");
        }
        if (findValueInArray("Description", ColumnName)) {
            grid.showColumn("Description");
        }
        else {
            grid.hideColumn("Description");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();

});
function gridLoadHideColumn() {
    var _url = '/ClockInClockOut/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ClockInClockOutGrid").data("kendoGrid");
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
                var grid = $("#ClockInClockOutGrid").data("kendoGrid");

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

    var grid = $("#ClockInClockOutGrid").data("kendoGrid");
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
        var _url = '/ClockInClockOut/SaveGridColumnDynamic';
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

function CStartTimePic() {
    //var start = $('.startTime').val(); 
    //var end = $('.endTime').val(); 
    //if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {

    //}
    //else if ($('.endTime').val() != '') {
    //    toastr.info("Please select valid start time!.", "Validation");
    //    $('.endTime').val('');
    //}
}

function CEndTimePic() {
    //var start = $('.startTime').val(); 
    //var end = $('.endTime').val(); 
    //var breakendTime = $('#BreakEndTime').val();

    //if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {

    //}
    //else {
    //    toastr.info("End time cannot be less than start time.", "Validation");
    //    $('.endTime').val('');
    //}

    //if (breakendTime != "" && convertTime12to24(end) < convertTime12to24(breakendTime)) {
    //    toastr.info("Please select valid end time!.", "Validation");
    //    $('.endTime').val('');
    //}
}

function CBreakStartTimePic() {
    //var startTime = $(".startTime").val(); 
    //var start = $('#BreakStartTime').val(); 
    //var end = $('#BreakEndTime').val(); 
    //if (start != "" || end != "") {
    //    if (start != "" && end == "") {
    //        $('#BreakEndTime').addClass('breakendTime');
    //    } else {
    //        $('#BreakEndTime').removeClass('breakendTime');
    //    }

    //    if ((convertTime12to24(start) <= convertTime12to24(end)) || end == '') {

    //    }
    //else if ($('#BreakEndTime').val() != '') {
    //    toastr.info("Please select valid break start time!.", "Validation");
    //    $('#BreakEndTime').val('');
    //}

    //if (convertTime12to24(start) < convertTime12to24(startTime)) {
    //    toastr.info("Break Start time cannot be grater than start time..", "Validation");
    //    $('#BreakStartTime').val('');
    //}
    //} else {
    //    $('#BreakEndTime').removeClass('breakendTime');
    //    $('#BreakStartTime').removeClass('breakstartTime');
    //}
}

function CBreakEndTimePic() {
    //var endTime = $(".endTime").val(); 
    //var start = $('#BreakStartTime').val(); 
    //var end = $('#BreakEndTime').val(); 
    //if ((convertTime12to24(start) <= convertTime12to24(end)) || end == '') {

    //}
    //else {
    //    toastr.info("Break End time cannot be less than break start time.", "Validation");
    //    $('#BreakEndTime').val('');
    //}
    //if ((endTime != "" && end != "") && convertTime12to24(endTime) < convertTime12to24(end)) {
    //    toastr.info("Break End time cannot be grater than end time.", "Validation");
    //    $('#BreakEndTime').val('');
    //}
}


function ClockInClockOutValidation() {
    $("#formClockInClockOut").validate({
        rules: {
            JobDate: { required: true },
            EmployeeId: { required: true },
            StartTime: { required: true },
            EndTime: { required: true }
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
    //jQuery.validator.addClassRules("breakstartTime", {
    //    required: true,
    //});
    //jQuery.validator.addClassRules("breakendTime", {
    //    required: true,
    //});
}


function SearchClockInClockOut() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ClockInClockOutGrid").data("kendoGrid").dataSource.page(1);
    } else if ($('#FromDate').val() != "" && $('#ToDate').val() != "") {
        $("#ClockInClockOutGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchClockInClockOut();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    $('#FromDate').val('');
    $('#ToDate').val('');
    ClearAllFilters("ClockInClockOutGrid");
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

$(function () {
    $('#datetimepicker1').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ApproveOrReject(Id, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(Id);
            $("#statusCode").val(2);
            $("#lblReason").text("Approve Reason ")
            $("#modal-common .modal-title").text("Approve Reason");
            return;
        }
        status = 2;
        statusText = "Approve";
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(Id);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

    var result = confirm("Are you sure want to " + statusText + "?");
    if (result) {
        $.ajax({
            type: "POST",
            url: '/ClockInClockOut/ChangeApprovedStatus',
            data: { Id: Id, approvedStatus: status },
            dataType: "json",
            success: function (res) {
                if (res.Code == 200) {
                    $('#ClockInClockOutGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Msg, "Error");
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data", "Error");*/
            }
        });
        return false;
    }
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/ClockInClockOut/ChangeApprovedStatus',
        data: { Id: Id, approvedStatus: status, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                $('#ClockInClockOutGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Msg, "Error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });
    $("#modal-common").modal('hide');
});


function deleteItemCodeRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ClockInClockOut/Delete";
        $.ajax({
            url: _url,
            data: { Id: id },
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $("#ClockInClockOutGrid").data("kendoGrid").dataSource.read();
                }
                else {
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


function ClockInClockOutEmployeeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ClockInClockOut/ClockInClockOutEmployeeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ClockInClockOutSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ClockInClockOut/ClockInClockOutSupervisorFilter"
            }
        },
        optionLabel: "--Select--"
    });
}