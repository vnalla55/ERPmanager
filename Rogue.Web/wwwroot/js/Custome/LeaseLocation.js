function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}
//$("#AFENumber").autocomplete({
//    source: function (request, response) {
//        var _url = "/JobTicket/GetAFEs?afeName=" + $('#AFENumber').val() + "&customerId=" + $("#CustomerId").val();
//        $.ajax({
//            url: _url,
//            success: function (data) {
//                if (data != undefined && data.length > 0) {
//                    response($.map(data, function (item) {
//                        return {
//                            label: item.AFENumber,
//                            value: item.AFENumber,
//                            LeaseLocationId: item.LeaseLocationId,
//                            LeaseLocationName: item.LeaseLocationName
//                        };
//                    }))
//                }
//            },
//            error: function (XMLHttpRequest, textStatus, errorThrown) {
//                var err = eval("(" + XMLHttpRequest.responseText + ")");
//                alert(err.Message)
//            },
//            complete: function (jqXHR, status) {
//            }
//        });
//    },
//    select: function (event, ui) {
//        $("#LeaseLocationId").val(ui.item.LeaseLocationId.toUpperCase()).trigger("change");
//    },
//    minLength: 3
//}).autocomplete("instance")._renderItem = function (ul, item) {
//    return $("<li>")
//        .append("<div><strong>" + item.label + "</strong><br><em style='color: gray;'>"
//            + item.LeaseLocationName + "</em></div>")
//        .appendTo(ul);
//};
$(document).ready(function () {
    if ($("#AFENumber").length > 0 && $.ui && $.ui.autocomplete) {
        $("#AFENumber").autocomplete({
            source: function (request, response) {
                var _url = "/JobTicket/GetAFEs?afeName=" + $('#AFENumber').val() + "&customerId=" + $("#CustomerId").val();
                $.ajax({
                    url: _url,
                    success: function (data) {
                        if (data?.length > 0) {
                            response($.map(data, function (item) {
                                return {
                                    label: item.AFENumber,
                                    value: item.AFENumber,
                                    LeaseLocationId: item.LeaseLocationId,
                                    LeaseLocationName: item.LeaseLocationName
                                };
                            }));
                        }
                    }
                });
            },
            select: function (event, ui) {
                $("#LeaseLocationId").val(ui.item.LeaseLocationId.toUpperCase()).trigger("change");
            },
            minLength: 3
        });

        // Only override if instance exists
        var afeAutocomplete = $("#AFENumber").autocomplete("instance");
        if (afeAutocomplete) {
            afeAutocomplete._renderItem = function (ul, item) {
                return $("<li>")
                    .append("<div><strong>" + item.label + "</strong><br><em style='color: gray;'>"
                        + item.LeaseLocationName + "</em></div>")
                    .appendTo(ul);
            };
        }
    }
});

function showHideRowLL(row) {
    if ($("#" + row).is(':visible')) {
        $("#" + row).toggle();
    } else {
        var _url = '/LeaseLocation/ViewHistoryDetail';
        $.ajax({
            url: _url,
            type: 'GET',
            data: { id: row },
            success: function (result) {
                $("#tbl-" + row + " tbody").html(result);
                $("#" + row).toggle();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

$(document).ready(function () {

    $(".download").click(function () {
        var grid = $("#LeaseLocationGrid").data("kendoGrid");
        var options = {
            format: $(this).data("format"),
            title: "LeaseLocation"
        }
        $("#export-data").val(encodeURIComponent(JSON.stringify(options)));
        $("#export-model").val(encodeURIComponent(JSON.stringify(grid.columns)));
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });


    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function () {
        $('#columname').selectpicker('refresh');
        var grid = $("#LeaseLocationGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Lease Location Name", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Branch Name", ColumnName)) {
            grid.showColumn("BranchName");
        }
        else {
            grid.hideColumn("BranchName");
        }
        if (findValueInArray("AFE # / Property #", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Address", ColumnName)) {
            grid.showColumn("Address");
        }
        else {
            grid.hideColumn("Address");
        }
        if (findValueInArray("State", ColumnName)) {
            grid.showColumn("State");
        }
        else {
            grid.hideColumn("State");
        }
        if (findValueInArray("County", ColumnName)) {
            grid.showColumn("County");
        }
        else {
            grid.hideColumn("County");
        }
        if (findValueInArray("City", ColumnName)) {
            grid.showColumn("City");
        }
        else {
            grid.hideColumn("City");
        }
        if (findValueInArray("Submitted by", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
        if (findValueInArray("Updated Date", ColumnName)) {
            grid.showColumn("UpdatedDate");
        }
        else {
            grid.hideColumn("UpdatedDate");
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
        var grid = $('#LeaseLocationGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});

function gridLoadHideColumn() {
    var _url = '/LeaseLocation/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#LeaseLocationGrid").data("kendoGrid");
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
                var grid = $("#LeaseLocationGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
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

    var grid = $("#LeaseLocationGrid").data("kendoGrid");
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
    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'LeaseLocationId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'LeaseLocationId') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
    //    }
    //}

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/LeaseLocation/SaveGridColumnDynamic';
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

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchLeaseLocation() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#LeaseLocationGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchLeaseLocation();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("LeaseLocationGrid");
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

function Delete(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/LeaseLocation/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#LeaseLocationGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


$(document).on("change", "#StateId", function (e) {
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CountyId").empty();
                $("#CountyId").append("<option value>-- Select --</option>");
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                $("#CountyId").empty();
                $("#CountyId").append("<option value>-- Select --</option>");
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

//$(document).on("change", "#CustomerId", function (e) {
//    var _url = '/LeaseLocation/GetBranchLocation?CustomerId=' + $(this).val();
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            $("#BranchsIds").empty();
//            if (response.Code == 200 && response.Data != undefined) {
//                if (response.Data.length > 0) {
//                    for (var i = 0; i < response.Data.length; i++) {
//                        $("#BranchsIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
//                    }
//                }
//            }
//            $("#BranchsIds").trigger("chosen:updated");
//        },
//        error: function () {
//        }
//    });

//});


//$(document).on("change", "#CustomerId", function () {
//    const customerId = $(this).val();

//    // Reset fields
//    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");
//    $("#BranchIds").empty().append("<option value=''>-- Select Branch --</option>").trigger("chosen:updated");
//    $("#LeaseLocationId").empty().append("<option value=''>-- Select Lease Location --</option>");

//    if (!customerId) return;

//    // 1. Get Sub Customers based on CustomerId
//    $.ajax({
//        url: '/LeaseLocation/GetSubCustomers?customerId=' + customerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const data = response.Data || [];
//            $.each(data, function (i, item) {
//                $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load sub customers.");
//        }
//    });

//    // 2. Get Branch Locations for the Customer
//    $.ajax({
//        url: '/LeaseLocation/FillBranchsLocations?CustomerId=' + customerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const branches = response.Data?.ListOfBranch || [];
//            $.each(branches, function (i, item) {
//                $("#BranchIds").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//            $("#BranchIds").trigger("chosen:updated");
//        },
//        error: function () {
//            toastr.error("Failed to load branch locations.");
//        }
//    });
//});

//$(document).on("change", "#SubCustomerId", function () {
//    const subCustomerId = $(this).val();
//    $("#LeaseLocationId").empty().append("<option value=''>-- Select Lease Location --</option>");

//    if (!subCustomerId) return;

//    // 3. Get Lease Locations based on SubCustomerId
//    $.ajax({
//        url: '/LeaseLocation/FillLeaseLocationsBySubCustomer?subCustomerId=' + subCustomerId, // Updated URL
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const leases = response.Data || [];
//            $.each(leases, function (i, item) {
//                $("#LeaseLocationId").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load lease locations.");
//        }
//    });
//});


$(document).on("change", "#CountyId", function (e) {
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
                else {
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

////function LeaseApprove(Id) {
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
////    var _url = '/LeaseLocation/ChangeApprovedStatus';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { leaseId: Id, approvedStatus: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                $('#LeaseLocationGrid').data('kendoGrid').dataSource.read();
////                toastr.success(res.Message, "Success");
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}

////function LeaseReject(Id) {
////    if (!confirm('Are you sure, you want to Reject ?')) {
////        return;
////    }
////    else {
////        $("#modal-common").modal('show');
////        $("#id").val(Id);
////        $("#statusCode").val(3)
////        $("#lblReason").text("Reject Reason ")
////        $("#modal-common .modal-title").text("Reject Reason");
////        return;
////    }
////    var statuscode = 3;
////    var _url = '/LeaseLocation/ChangeApprovedStatus';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { leaseId: Id, approvedStatus: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                $('#LeaseLocationGrid').data('kendoGrid').dataSource.read();
////                toastr.success(res.Message, "Success");
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}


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
$(document).on("change", "#BranchIds", function () {
    const selectedBranchIds = $("#BranchIds").val();

    $("#CustomerId").empty().append("<option value=''>-- Select Customer --</option>");
    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");

    if (!selectedBranchIds || selectedBranchIds.length === 0) return;

    $.ajax({
        url: '/Common/CustomerFilterByBranch',
        type: "GET",
        data: { branchIds: selectedBranchIds },
        traditional: true,
        dataType: "json",
        success: function (response) {
            debugger;
            if (response && response.length > 0) {
                response.forEach(function (item) {
                    $("#CustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
                });
            } else {
                toastr.warning("No customers found for the selected branch.");
            }
        },
        error: function () {
            toastr.error("Failed to load customers.");
        }
    });
});

$(document).on("change", "#CustomerId", function () {
    const customerId = $(this).val();

    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");
    $("#LeaseLocationId").empty().append("<option value=''>-- Select Lease Location --</option>");

    if (!customerId) return;

    $.ajax({
        url: '/Common/GetSubCustomers?customerId=' + customerId,
        type: "GET",
        dataType: "json",
        success: function (response) {
            $.each(response.Data || [], function (i, item) {
                $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
            });
        },
        error: function () {
            toastr.error("Failed to load sub customers.");
        }
    });
});

$(document).ready(function () {
    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formLeaseLocation'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $("#btnExportAFEHistory").css({ "pointer-events": "none" });
        $("#btnFilter").css({ "pointer-events": "none" });
        $('button').prop('disabled', false);
    }

    $(document).on("submit", "#formLeaseLocation", function (e) {
        LeaseLocationValidation();
        e.preventDefault();
        const selectedBranches = $("#BranchIds").val(); // array of string
        if (selectedBranches && selectedBranches.length > 0) {
            $('input[name="BranchsIdsJson"]').val(JSON.stringify(selectedBranches.map(Number)));
        }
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
                    window.location.href = "Index";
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

function LeaseLocationValidation() {
    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formLeaseLocation").validate({
        ignore: "",
        rules: {
            LeaseLocationName: { required: true, maxlength: 100 },
            CustomerId: { required: true },
            AFENumber: { maxlength: 100 },
            //ZipCode: { Address: 20 },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
             Latitude: { maxlength: 255 },
            Longitude: { maxlength: 255 },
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

function AFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/AFEFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function LeaseLocFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/LeaseLocFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/CustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/ByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CityFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/CityFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StateFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/StateFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CountryFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/LeaseLocation/CountryFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/LeaseLocation/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$('#gmaplatlng').hide();
$('#Latitude').keyup(function () {
    const str = $('#Latitude').val();
    if (isEmptyOrSpaces(str)) {
        // error
        toastr.info("Please enter latitude.", "Info");
        return;
    }
    initMap();
});
$('#Longitude').keyup(function () {
    const str = $('#Longitude').val();
    if (isEmptyOrSpaces(str)) {
        // error
        toastr.info("Please enter longitude.", "Info");
        return;
    }
    initMap();
});


function isEmptyOrSpaces(str) {
    return str === null || str.match(/^ *$/) !== null;
}

function initMap() {
    var lat = $('#Latitude').val();
    var long = $('#Longitude').val();
    if (lat != null && lat != "" && long != null && long != "") {

        // Regular expression to check if string is a latitude and longitude
        const regexExp = /^((\-?|\+?)?\d+(\.\d+)?),\s*((\-?|\+?)?\d+(\.\d+)?)$/gi;
        // String with latitude and longitude separated by comma
        var str = lat + "," + long;
        if (regexExp.test(str)) {

            var latitude = parseFloat(lat);
            var longitude = parseFloat(long);
            var myLatLng = { lat: latitude, lng: longitude };

            var map = new google.maps.Map(document.getElementById('gmaplatlng'), {
                center: myLatLng,
                zoom: 15
            });

            var marker = new google.maps.Marker({
                position: myLatLng,
                map: map,
                //title: 'Hello World'

                // setting latitude & longitude as title of the marker
                // title is shown when you hover over the marker
                title: latitude + ', ' + longitude
            });
            $('#gmaplatlng').show();
        } else {
            //$('#LatitudeLongitude').val('');
            //toastr.error("Please enter valid latitude and longitude.", "Error");
            return;
        }
    }
}

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#LeaseLocationGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus"); // Get the approved status attribute

        if (approvedStatus == "1") { // Check if approved status is 1
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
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
                    url: '/LeaseLocation/ChangeApprovedStatus',
                    data: { lIdS: idSArr, status: status },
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
        toastr.info("Please select at least one lease location when the status is pending.", "Validation");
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
                url: '/LeaseLocation/ChangeApprovedStatus',
                data: { lIdS: JobTicketId, status: status },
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
    } if (txtReason.length > 250) {
        toastr.info("Maximum 250 characters are allowed!", "Validation");
        return false;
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
        url: '/LeaseLocation/ChangeApprovedStatus',
        data: { lIdS: IdS, status: status, rejectReason: txtReason },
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
    $('#LeaseLocationGrid').data('kendoGrid').dataSource.read();
}

$('#btnImportLeaseLoc').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/LeaseLocation/UploadExcel";
    formData = new FormData();
    formData.append("files", $('#FileUpload')[0].files[0]);
    $.ajax({
        url: url,
        type: "POST",
        data: formData,
        cache: false,
        contentType: false, // Not to set any content header  
        processData: false, // Not to process data                                 
        success: function (res) {
            if (res.Code == 200) {

                if (res.Data && res.Data.length > 0) {
                    let html = '';
                    html += '<table style="display: block;height: 500px;overflow: scroll;" id="tblInvalidImportInputs" class="table" cellpadding="0" cellspacing="0">' +
                        '<thead><tr>' +
                        '<th style="width:150px">Lease Location</th>' +
                        '<th style="width:150px">Customer</th>' +
                        '<th style="width:150px">Address</th>' +
                        ////'<th style="width:150px">AFE#</th>' +
                        '<th style="width:150px">City</th>' +
                        '<th style="width:150px">State</th>' +
                        '<th style="width:150px">Zipcode</th>' +
                        '<th style="width:150px">Status</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<td>' + res.Data[i].LeaseLocationName + '</td>';
                        html += '<td>' + res.Data[i].CustomerName + '</td>';
                        html += '<td>' + res.Data[i].Address + '</td>';
                        ////html += '<td>' + res.Data[i].AFENumber + '</td>';
                        html += '<td>' + res.Data[i].City + '</td>';
                        html += '<td>' + res.Data[i].State + '</td>';
                        html += '<td>' + res.Data[i].ZipCode + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#LeaseLocTbl .modal-body").html(html);
                    $("#LeaseLocTbl").modal('show');
                }

                $("#LeaseLocationGrid").data("kendoGrid").dataSource.read();
                $('#FileUpload').val('');
                toastr.success(res.Message, "Success");
                //window.location.reload();
            } else if (res.Code == 400) {
                toastr.info(res.Message, "Validation");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });

});

function exportAllPages() {
    var request = GetGridDataSourceRequest("LeaseLocationGrid");
    var dataSource = $("#LeaseLocationGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/LeaseLocation/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
function ShowLeaseLocation(data) {
    var html = "";
    if (data != null && data != undefined) {
        if (data.BranchName != undefined && data.BranchName != null && data.BranchName.length > 1) {
            var namesArray = data.BranchName.split("@,@").map(name => name.trim());
            for (var i = 0; i < namesArray.length; i++) {
                html += namesArray[i];
                if (i == 2) {
                    html += '<a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + data.BranchName + '`,`' + data.CustomerName + '`)">...more</a>'
                    break;
                }
                html += "</br>";
            }
        }
    }
    return html;
}

function ViewLeaseLocation(BranchName, CustomerName) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(CustomerName + " - Branches");
    const tableBody = $('#BranchTable tbody');
    tableBody.empty();
    BranchName.split("@,@").forEach((name, index) => {
        const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
        tableBody.append(row); // Append the row to the table body
    });
    $("#ViewNote").modal('show');
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#LeaseLocationGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {
        
            if (!confirm('Are you sure, you want to Delete ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/LeaseLocation/AllDelete',
                    data: { ids: idSArr},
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
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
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
        toastr.info("Please select at least one Lease Location.", "Validation");
    }
}