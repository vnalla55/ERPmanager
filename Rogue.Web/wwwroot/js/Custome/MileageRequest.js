var hdnCustomerIds = [];
$(document).ready(function () {
    $(function () {
        $('#datetimepickers').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });

    if ($('#formMileageRequest').length > 0) {
        $('#Customers').select2({
            closeOnSelect: false
        });
    }

    $("#MileageSettingId").change(function () {
        if ($(this).val() != null && $(this).val() != "") {

            var _url = '/MileageRequest/GetMileageSetting?mileageSettingId=' + $(this).val();
            $.ajax({
                url: _url,
                type: 'GET',
                data: "",
                contentType: 'application/json; charset=utf-8',
                success: function (data) {
                    if (data != null) {
                        $('#dvMileageSetting').show();
                        $('#Billable').val(data.Billable);
                        //$('#hdnBillable').val(data.Billable);
                        $('#RatePerMile').val(parseFloat(data.RatePerMile).toFixed(2));
                        //$('#hdnRatePerMile').val(parseFloat(data.RatePerMile).toFixed(2));
                        $('#BillableRate').val(parseFloat(data.BillableRate).toFixed(2));
                        //$('#hdnBillableRate').val(parseFloat(data.BillableRate).toFixed(2));
                        //$('.hdnCustomerIds').val(data.Customers);
                        if (data.ListOfCustomer.length > 0) {
                            $("#Customers").empty();
                            for (var i = 0; i < data.ListOfCustomer.length; i++) {
                                if (data.ListOfCustomer[i].Selected == true) {
                                    hdnCustomerIds.push(data.ListOfCustomer[i].Value);
                                    $("#Customers").append("<option value='" + data.ListOfCustomer[i].Value + "' selected='selected'>" + data.ListOfCustomer[i].Text + " </option>");
                                }
                                else {
                                    $("#Customers").append("<option value='" + data.ListOfCustomer[i].Value + "'>" + data.ListOfCustomer[i].Text + " </option>");
                                }
                            }
                            /*$("#ItemClassId").val(response.Data[0].Value);*/
                        }
                        else {
                            $("#Customers").empty();
                            $("#Customers").append("<option value>-- Select --</option>");
                        }
                        $('#Customers').select2({
                            closeOnSelect: false
                        });
                        $('.hdnCustomerIds').val(hdnCustomerIds);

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
            $('#dvMileageSetting').hide();
        }
    });

    $(document).on("submit", "#formMileageRequest", function (e) {
        MileageRequestValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    //$('#Customers').val(hdnCustomerIds);
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    //toastr.success(res.Message, "Success");
                    window.location.href = "/MileageRequest/Index";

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
        var _url = '/MileageRequest/MileageRequestApproveReject';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: status, reason: txtReason },
            success: function (res) {
                if (res.Code == 200) {
                    $('#MileageRequestGrid').data('kendoGrid').dataSource.read();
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

    $(document).on("change", "#columname", function (e) {
        var grid = $("#MileageRequestGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Date", ColumnName)) {
            grid.showColumn("Date");
        }
        else {
            grid.hideColumn("Date");
        }
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("Employeename");
        }
        else {
            grid.hideColumn("Employeename");
        }
        if (findValueInArray("Mileage", ColumnName)) {
            grid.showColumn("Mileage");
        }
        else {
            grid.hideColumn("Mileage");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("Billable");
        }
        else {
            grid.hideColumn("Billable");
        }
        if (findValueInArray("Rate Per Mile ($)", ColumnName)) {
            grid.showColumn("RatePerMile");
        }
        else {
            grid.hideColumn("RatePerMile");
        }
        if (findValueInArray("Billable Rate ($)", ColumnName)) {
            grid.showColumn("BillableRate");
        }
        else {
            grid.hideColumn("BillableRate");
        }
        if (findValueInArray("Field Ticket Number", ColumnName)) {
            grid.showColumn("FieldTicketNumber");
        }
        else {
            grid.hideColumn("FieldTicketNumber");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    gridLoadHideColumnMileage();

});
$("#columname").selectpicker({
    liveSearch: true
});
function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchMileageRequest() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#MileageRequestGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchMileageRequest();
    }
});

function ClearSearchMileageRequest() {
    $("#SearchText").val('');
    ClearAllFilters("MileageRequestGrid");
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

function gridLoadHideColumnMileage() {
    var _url = '/MileageRequest/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#MileageRequestGrid").data("kendoGrid");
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
                var grid = $("#MileageRequestGrid").data("kendoGrid");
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


function gridSaveColumnMileage() {

    var grid = $("#MileageRequestGrid").data("kendoGrid");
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
        var _url = '/MileageRequest/SaveGridColumnDynamic';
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


function MileageRequestValidation() {
    $("#formMileageRequest").validate({
        rules: {
            EmployeeId: { required: true },
            Date: { required: true },
            MileageSettingId: { required: true }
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

function deleteMileageRequest(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/MileageRequest/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#MileageRequestGrid').data('kendoGrid').dataSource.read();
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

function MileageRequestRejectApprove(Id) {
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
    var _url = '/MileageRequestGrid/MileageRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#MileageRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function MileageRequestReject(Id) {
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
    var _url = '/MileageRequestGrid/MileageRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#MileageRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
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
                read: "/MileageRequest/BillableStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function MileageRequestApprovedStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/MileageRequest/MileageRequestApprovedStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function GetEmployeeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/MileageRequest/GetEmployeeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function GetMileageFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/MileageRequest/GetMileageFilter"
            }
        },
        optionLabel: "--Select--"
    });
}