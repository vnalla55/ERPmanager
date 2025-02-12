function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {



    if ($('#PaymentCycleIdValue').val() == '') {
        $('#PaymentCycleId').val('');
    }

    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formCustomer'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#gridCustomer').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
    $(document).on("change", "#ccolumname", function (e) {
        var grid = $("#gridCustomer").data("kendoGrid");
        var ColumnName = $("#ccolumname").val();
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Address", ColumnName)) {
            grid.showColumn("Address");
        }
        else {
            grid.hideColumn("Address");
        }
        if (findValueInArray("Customer/Company Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Email", ColumnName)) {
            grid.showColumn("Email");
        }
        else {
            grid.hideColumn("Email");
        }
        if (findValueInArray("Phone", ColumnName)) {
            grid.showColumn("Phone");
        }
        else {
            grid.hideColumn("Phone");
        }

        if (findValueInArray("Branch Locations", ColumnName)) {
            grid.showColumn("BranchNames");
        }
        else {
            grid.hideColumn("BranchNames");
        }

        if (findValueInArray("Parent Customer", ColumnName)) {
            grid.showColumn("ParentCustomerName");
        }
        else {
            grid.hideColumn("ParentCustomerName");
        }

    });


    CgridLoadHideColumn();

    $(document).on("change", "#PaymentCycleId", function (e) {
        var paymentTerm = $(this).val();
        if (paymentTerm != undefined && paymentTerm == "-1") {
            var vendorId = $("#CustomerId").val();
            var _url = '/Customer/AddPaymentTerm';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorId },
                success: function (result) {
                    $("#PaymentTermPopUp").modal('show');
                    $("#PaymentTermPopUp .modal-title").html("Add Payment Term");
                    $("#PaymentTermPopUp .modal-body").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
    });

    var newPaymentTermOptions = [];

    $(document).on("submit", "#formAddPaymentTerm", function (e) {
        PaymentTermValidation();

        var lastValPc = $("#PaymentTermPopUp #PaymentTermName").val();
        if (parseInt($("#CustomerId").val()) == 0 && newPaymentTermOptions.includes(lastValPc)) {
            toastr.info("Payment Term already exist!", "Validation");
            return false;
        }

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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#PaymentTermPopUp #PaymentTermName").val() + " </option>";
                    $("#PaymentTermPopUp #PaymentTermName").val('');
                    $("#PaymentTermPopUp").modal('hide');
                    $("#PaymentCycleId").append(optionAddhtml);
                    var lastVal = $('#PaymentCycleId option:last').text().trim();
                    newPaymentTermOptions.push(lastVal);
                    $("#PaymentCycleId option:contains(" + lastVal + ")").attr('selected', 'selected');
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });


    toggleParentCustomer();
    $('#IsSubCustomer').change(function () {
        toggleParentCustomer();
    });

    if ($("#ParentCustomerId").length > 0) {
        $("#ParentCustomerId").select2({
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });
    }

    $(document).on("click", "#btnAddAttachment", function () {
        var customerId = $('#CustomerId').val();
        var rowCount = $('.data-item').length;
        var _url = '/Customer/AddCustomerAttachment';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { customerId: customerId },
            success: function (result) {
                $("#MainAttachmentTable tbody").append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function PaymentTermValidation() {
    $("#formAddPaymentTerm").validate({
        rules: {
            PaymentTermName: { required: true, maxlength: 200 }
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

function SearchCustomer() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#gridCustomer").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchCustomer();
    }
});

function deleteVendorRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/Customer/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#gridCustomer').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("gridCustomer");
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

$(document).ready(function () {
    $(document).on("change", "#OvertimeRateEnabled", function (e) {
        var IsOverTimeRate = $('#OvertimeRateEnabled').is(":checked");
        if (IsOverTimeRate) {
            $('#OvertimeRate').removeClass("d-none");
        }
        else {
            $('#OvertimeRate').addClass("d-none");
            $('#OvertimeRate').val(0);
        }
    });

    $("#OvertimeRateEnabled").trigger("change");

    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#gridCustomer").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/Customer/Delete';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected Customer?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (d) {
                        if (d.status) {
                            $('#gridCustomer').data('kendoGrid').dataSource.read();
                            toastr.success(res.Message, "Success");
                        }
                        else {
                            toastr.success(res.Message, "Error");
                        }
                    },
                    error: function (err) {
                        toastr.error(err, "Error");
                    }
                });
            }
        }
        else {
            toastr.info('Please select at least one Customer.', "Validation");
        }
    });

    $(document).on("submit", "#formCustomer", function (e) {
        CustomerValidation();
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
                    window.location.href = "Index";
                    toastr.success(res.Message, "Success");
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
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

function CustomerValidation() {

    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');
    $("#formCustomer").validate({
        /*ignore: ".ignore",*/
        rules: {
            /* BranchIds: { required: true },*/
            CustomerName: { required: true, maxlength: 200 },
            //Phone: { maxlength: 20 },
            Email: { email: true, maxlength: 100 },
            Address: { maxlength: 250 },
            //ZipCode: { maxlength: 20 },
            PhoneNo: { maxlength: 10, regex: "^[0-9]{10}$" },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
            ParentCustomerId: { required: true }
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

    jQuery.validator.addClassRules('IsParentRequired', {
        required: true
    });
    jQuery.validator.addClassRules('AttachmentsNameValid', {
        required: true
    });
    jQuery.validator.addClassRules('AttachmentsDisplayNameValid', {
        required: true
    });
}

$(document).on("change", "#CustomerSalesTaxTypeId", function (e) {
    if (parseInt($(this).val()) == 4) {
        $(".divddlCusTax").removeClass("d-none");
        $(".divCusTax").removeClass("d-none");
        var _url = '/Customer/FillCustomTaxRates';
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CustomTaxRatesId").empty();
                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CustomTaxRatesId").append("<option attr-Tax='" + response.Data[i].TaxPercentage + "' value='" + response.Data[i].Id + "'>" + response.Data[i].CustomTaxName + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#CustomTaxRatesId").empty();
                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
    else {
        $(".divddlCusTax").addClass("d-none");
        $(".divCusTax").addClass("d-none");
    }
});

$(document).on("change", "#CustomTaxRatesId", function (e) {
    var tax = 0;
    var element = $(this).find('option:selected');
    tax = element.attr("attr-Tax");
    if (tax != undefined && tax != null)
        tax = parseFloat(tax).toFixed(3) + " %";
    else
        tax = "0 %";
    $(".lblCusTax").text(tax);
});

$(document).on("change", "#StateId", function (e) {
    var _url = '/Customer/FillCountyDdl?stateId=' + $(this).val();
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
            } else {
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

$(document).on("change", "#CountyId", function (e) {
    var _url = '/Customer/FillCityDdl?countyId=' + $(this).val();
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
            } else {
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});


$("#ccolumname").selectpicker({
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

function CgridSaveColumn() {
    var grid = $("#gridCustomer").data("kendoGrid");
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
    //        if (data.ColumnName != 'CustomerId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'CustomerId') {
    //            arr.push(data);
    //        }
    //    }
    //}
    if (arr.length > 0) {
        var _url = '/Customer/SaveGridColumnDynamic';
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

function CgridLoadHideColumn() {
    var _url = '/Customer/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#gridCustomer").data("kendoGrid");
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
                var grid = $("#gridCustomer").data("kendoGrid");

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

function CustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
$('#btnImportCustomer').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/Customer/CustomerUploadExcel";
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
                        '<th style="width:150px">Customer/ Company Name</th>' +
                        '<th style="width:150px">Phone</th>' +
                        '<th style="width:150px">Invoice File Type</th>' +
                        '<th style="width:150px">Description / Note</th>' +
                        '<th style="width:150px">Address</th>' +
                        '<th style="width:150px">State</th>' +
                        '<th style="width:150px">County</th>' +
                        '<th style="width:150px">City</th>' +
                        '<th style="width:150px">Zip Code</th>' +
                        '<th style="width:150px">Show UOM Time In Invoice</th>' +
                        '<th style="width:150px">Overtime Rate</th>' +
                        '<th style="width:150px">Overtime Rate Value</th>' +
                        '<th style="width:150px">Customer Sales Tax Type</th>' +
                        '<th style="width:150px">Custom Tax Name</th>' +
                        '<th style="width:150px">Payment Terms</th>' +

                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<tr><td>' + res.Data[i].CustomerName + '</td>';
                        html += '<td>' + res.Data[i].Phone + '</td>';
                        html += '<td>' + res.Data[i].InvoiceFileType + '</td>';
                        html += '<td>' + res.Data[i].Description + '</td>';
                        html += '<td>' + res.Data[i].Address + '</td>';
                        html += '<td>' + res.Data[i].State + '</td>';
                        html += '<td>' + res.Data[i].County + '</td>';
                        html += '<td>' + res.Data[i].City + '</td>';
                        html += '<td>' + res.Data[i].ZipCode + '</td>';
                        html += '<td>' + res.Data[i].IsShowUOMStartEndDateInInvoice + '</td>';
                        html += '<td>' + res.Data[i].OvertimeRate + '</td>';
                        html += '<td>' + res.Data[i].OvertimeRateValue + '</td>';
                        html += '<td>' + res.Data[i].CustomerSalesTaxType + '</td>';
                        html += '<td>' + res.Data[i].CustomTaxRates + '</td>';
                        html += '<td>' + res.Data[i].PaymentCycle + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#CustomberTbl .modal-body").html(html);
                    $("#CustomberTbl").modal('show');
                }

                $("#gridCustomer").data("kendoGrid").dataSource.read();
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
    var request = GetGridDataSourceRequest("gridCustomer");
    var dataSource = $("#gridCustomer").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/Customer/ExportAllCustomer' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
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


function showBranchNameList(data) {
    var html = "";
    if (data != null && data != undefined) {
        if (data.BranchNames != undefined && data.BranchNames != null && data.BranchNames.length > 1) {
            var namesArray = data.BranchNames.split("#").map(name => name.trim());
            for (var i = 0; i < namesArray.length; i++) {
                html += namesArray[i];
                if (i == 2) {
                    html += '<a href="javascript:void(0)" onClick="ViewMoreBranchList(`' + data.BranchNames + '`,`' + data.CustomerName + '`)">...more</a>'
                    break;
                }
                html += "</br>";
            }
        }
    }
    return html;
}


function ViewMoreBranchList(branchNames, customerName) {
    $("#ViewMoreBranches").modal('show');
    $("#ViewMoreBranches .modal-title .modal-title").text(customerName + " - Branch Locations");

    let namesArray = branchNames.split("#").map(name => name.trim());
    let trhtml = "";
    namesArray.forEach((name, index) => {
        trhtml += `
                    <tr>
                      <td>${index + 1}</td> 
                      <td>${name}</td>      
                    </tr>`;
    });
    $("#ViewMoreBranches #tblViewMoreBranches tbody").html('');
    $("#ViewMoreBranches #tblViewMoreBranches tbody").append(trhtml);
}


function toggleParentCustomer() {
    if ($('#IsSubCustomer').is(':checked')) {
        $('#parentCustomerContainer').show();
        $("#parentCustomerContainer select").addClass('IsParentRequired');

    } else {
        $('#parentCustomerContainer').hide();
        $("#parentCustomerContainer select").removeClass('IsParentRequired');
        $("#ParentCustomerId").val('')
    }
}
function validatePhoneNumber(input) {
    input.style.borderColor = "";
    if (input.value != "") {
        var phoneRegex = /^[\+]?[0-9]{0,3}\W?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$/im;
        var phoneNumber = input.value;
        if (!phoneRegex.test(phoneNumber)) {
            toastr.error("Invalid phone number. Please enter a valid phone number.");
            input.focus();
            input.style.borderColor = "red";
        }
    }
}
function RemoveRow(that) {
    if (confirm('Are you sure, you want to delete ?')) {
        $(that).closest('tr').remove();
    }
}
function ShowImagePreview(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            /*$('#fileName').val(input.files[0].name);*/
            $(input).closest('tr').find(".fileName").val(input.files[0].name);
            $(input).closest('tr').find(".fileNamelink").addClass("d-none")
            $(input).closest('tr').find(".fileNameText").removeClass("d-none")
        };
        reader.readAsDataURL(input.files[0]);
    }
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#gridCustomer").data("kendoGrid");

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
                url: '/Customer/AllDelete',
                data: { ids: idSArr },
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
function CommonGridRefresh() {
    $('#gridCustomer').data('kendoGrid').dataSource.read();
}
