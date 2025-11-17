function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    $(function () {
        $('#datetimepickers').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    //PerDiemSettingId
    $("#PerDiemSettingId").change(function () {
        if ($(this).val() != null && $(this).val() != "") {

            $("#hdnPerDiem").val($(this).find("option:selected").text());

            var _url = '/PerDiemRequest/GetPerDiem?perdiemId=' + $(this).val();
            $.ajax({
                url: _url,
                type: 'GET',
                data: "",
                contentType: 'application/json; charset=utf-8',
                success: function (data) {
                    if (data != null) {
                        $('#dvperdiem').show();
                        $('#Billable').val(data.Billable);
                        $('#hfBillable').val(data.Billable);
                        $('#PayDiemRate').val(parseFloat(data.PayDiemRate).toFixed(2));
                        $('#hfPayDiemRate').val(parseFloat(data.PayDiemRate).toFixed(2));
                        $('#CustomerName').val(data.CustomerName);
                        $('#hfCustomerId').val(data.CustomerId);
                        $('#BillableRate').val(parseFloat(data.BillableRate).toFixed(2));
                        $('#hfBillableRate').val(parseFloat(data.BillableRate).toFixed(2));
                        $('#hfUOMId').val(data.UOMId);
                        $('#UOMName').val(data.UOMName);

                    } else {
                        toastr.info("No data found.", "Info");
                    }
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        } else {
            $('#dvperdiem').hide();
        }

    });

    $(document).on("submit", "#formPerDiemRequest", function (e) {
        PerDiemRequestValidation();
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
                    toastr.success(res.Message, "Success");
                    window.location.href = "/PerDiemRequest/Index";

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
        var _url = '/PerDiemRequest/PerDiemRequestApproveReject';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: status, reason: txtReason },
            success: function (res) {
                if (res.Code == 200) {
                    $('#PerDiemRequestGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                    $("#txtReason").val("");
                    $("#modal-common").modal('hide');
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, Error: function (err) {
                toastr.error(err, "Error");
            }
        });
        $("#modal-common").modal('hide');
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#PerDiemRequestGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("Date");
        }
        else {
            grid.hideColumn("Date");
        }
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("EmployeeName");
        }
        else {
            grid.hideColumn("EmployeeName");
        }
        if (findValueInArray("Per Diem", ColumnName)) {
            grid.showColumn("PerDiem");
        }
        else {
            grid.hideColumn("PerDiem");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("Billable");
        }
        else {
            grid.hideColumn("Billable");
        }
        if (findValueInArray("Per Diem Rate ($)", ColumnName)) {
            grid.showColumn("PayDiemRate");
        }
        else {
            grid.hideColumn("PayDiemRate");
        }
        if (findValueInArray("Billable Rate ($)", ColumnName)) {
            grid.showColumn("BillableRate");
        }
        else {
            grid.hideColumn("BillableRate");
        }
        if (findValueInArray("UOM", ColumnName)) {
            grid.showColumn("UOMName");
        }
        else {
            grid.hideColumn("UOMName");
        }
        if (findValueInArray("Field Ticket Number", ColumnName)) {
            grid.showColumn("JobTicketNumber");
        }
        else {
            grid.hideColumn("JobTicketNumber");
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
    var _url = '/PerDiemRequest/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#PerDiemRequestGrid").data("kendoGrid");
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
                var grid = $("#PerDiemRequestGrid").data("kendoGrid");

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

    var grid = $("#PerDiemRequestGrid").data("kendoGrid");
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
        var _url = '/PerDiemRequest/SaveGridColumnDynamic';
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


function PerDiemSettingApprovedStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/PerDiemSettingApprovedStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function BillableStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/BillableStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemRequestValidation() {
    $("#formPerDiemRequest").validate({
        rules: {
            EmployeeId: { required: true },
            PerDiemSettingId: { required: true },
            Date: { required: true }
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


function SearchPerDiamReq() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#PerDiemRequestGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPerDiamReq();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("PerDiemRequestGrid");
}

function GetFilteData(val) {
    FilterValue = val;
    $("#PerDiemRequestGrid").data("kendoGrid").dataSource.page(1);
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

function deletePerDiemRequest(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/PerDiemRequest/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#PerDiemRequestGrid').data('kendoGrid').dataSource.read();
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

function PerDimRequestApprove(Id) {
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
    var _url = '/PerDiemRequest/PerDiemRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#PerDiemRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function PerDimRequestReject(Id) {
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
    var statuscode = 3;
    var _url = '/PerDiemRequest/PerDiemRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#PerDiemRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}


function PerDiemRequestEmployeeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/PerDiemRequestEmployeeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemRequestNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/PerDiemRequestNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemRequestUOMFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/PerDiemRequestUOMFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PerDiemJTFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PerDiemRequest/PerDiemJTFilter"
            }
        },
        optionLabel: "--Select--"
    });
}