$(document).ready(function () {

    $("#CustomerId").change(function () {
        GetAfeNumber();
    });

    $("#LeaseLocationId").change(function () {
        GetAfeNumber();
    });

    var issaveAsDraft = false;
    $(document).on("click", "#IsSaveAsDraft", function () {
        issaveAsDraft = true;
    });

    $(document).on("submit", "#formJobBids", function (e) {
        JobBidsValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    arr.push({ name: "IsSaveAsDraft", value: issaveAsDraft, type: "bool" });
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.","Error");
            }
        });
        return false;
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
});

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function GetAfeNumber() {
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    var leaseId = $("#LeaseLocationId").val();
    if (leaseId == undefined || leaseId == "") {
        /*toastr.error("Please select Lease Location", "error");*/
        return;
    }
    var _url = '/JobBinds/GetAfeNumber';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, leaseLocId: leaseId },
        success: function (res) {
            if (res.Code == 200) {
                $("#AFENumber").val(res.Data);
            } else {
                toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            toastr.error("Error while inserting data","Error");
        }
    });
}

function JobBidsValidation() {
    $("#formJobBids").validate({
        rules: {
            CustomerId: { required: true },
            Status: { required: true },
            StartDate: { required: true },
            EndDate: { required: true },
            LeaseLocationId: { required: true },
            SupervisorId: { required: true },
            BidPrice: { required: true,min:1 }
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


    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#jobBidsGrid").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });

        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected JobBids?")) {
                var _url = '/JobBinds/Delete';
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (res) {
                        if (res.Code == 200) {
                            $('#jobBidsGrid').data('kendoGrid').dataSource.read();
                            toastr.success(res.Message, "Success");
                        } else {
                            toastr.error(res.Message, "Success");
                        }
                    },
                    error: function () {
                        toastr.error("Error while inserting data", "error");
                    }
                });
            }
        }
        else {
            showError('Please select at least one AFE Number.');
        }
    });
});
$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function JobBidsStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobBinds/JobBidsStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchJobBids() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#jobBidsGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchJobBids();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("jobBidsGrid");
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

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    if (txtReason == "" || txtReason == undefined || txtReason == null) {
        toastr.info("Please enter reject reason.", "Validation");
        return false;
    }
    var Id = $("#id").val();
    var status = 3;
    $.ajax({
        type: "POST",
        url: '/JobBinds/ChangeApprovedStatus',
        data: { jobBidId: Id, approvedStatus: status, rejectReason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                $('#jobBidsGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Msg, "Error");
            }
        },
        error: function () {
            toastr.error("Error while inserting data", "Error");
        }
    });
    $("#modal-common").modal('hide');
});

function ApproveOrReject(AFENumberId, status) {
    var statusText = "";
    if (status == "2") {
        status = 2;
        statusText = "Approve";
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(AFENumberId);
            $("#statusCode").val(3);
            status = 3;
            statusText = "Reject"
            return;
        }
    }

    var result = confirm("Are you sure want to " + statusText + "?");
    if (result) {
        $.ajax({
            type: "POST",
            url: '/JobBinds/ChangeApprovedStatus',
            data: { jobBidId: AFENumberId, approvedStatus: status },
            dataType: "json",
            success: function (res) {
                if (res.Code == 200) {
                    $('#jobBidsGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            error: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    }
}