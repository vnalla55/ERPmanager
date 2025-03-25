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
$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    if ($("#ItemCategoryId").length > 0) {
        $("#ItemCategoryId").select2({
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

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#CustomerPriceSheetGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});

function ShowPriceHistory(id) {

    const tableBody = $('#priceHistory tbody');
    tableBody.empty();
    var _url = '/Customer/GetCustomerPriceSheetHistory';
    $.ajax({
        url: _url,
        type: 'Get',
        data: { priceSheetId: id },
        success: function (result) {
            if (result.Code == 200) {
                result.Data.forEach((data, index) => {

                    const createdDate = data.CreatedDate ? new Date(data.CreatedDate) : null;
                    const formattedDate = createdDate ? createdDate.toLocaleDateString("en-US") : "";
                    const row = `<tr>
                <td>${data.ItemCodeName || ""}</td>
                
                <td>${data.UnitOfMeasureName || ""}</td>
                <td class="text-right">$ ${data.Price || ""}</td>
                <td>${formattedDate || ""}</td>
                <td>${data.ApprovedStatusText || ""}</td>
                <td>${data.ApprovedBy || ""}</td>
            </tr>`;
                    tableBody.append(row);
                });
                $("#ViewPriceHistory").modal('show');
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");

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
                    url: '/Customer/ApproveReject',
                    data: { cIdS: idSArr, status: status },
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
        toastr.info("Please select at least one Price.", "Validation");
    }
}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    var CusId = $("#CustomerId").val();
    return {
        SearchText: SearchText,
        customerId: CusId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("CustomerPriceSheetGrid");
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

function SearchVendor() {
    $("#CustomerPriceSheetGrid").data("kendoGrid").dataSource.page(1);
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchVendor();
    }
});

$(".AddCusPriceSheet").click(function (event) {
    window.location.href = "/Customer/AddCustomerPriceSheet?customerId=" + $("#CustomerId").val();
});

$(".btnReturnLst").click(function (event) {
    window.location.href = "/Customer/CustomerPriceSheet?customerId=" + $("#CustomerId").val();
});


$(document).ready(function () {
    $(document).on("submit", "#formCustProceSheet", function (e) {
        CustomerPriceSheetValidation();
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
                    window.location.href = "/Customer/CustomerPriceSheet?customerId=" + res.Data;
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

    $(document).on("submit", "#formCustPrice", function (e) {
        CustPriceValidation();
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

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Item Code", ColumnName)) {
            grid.showColumn("ItemCodeName");
        }
        else {
            grid.hideColumn("ItemCodeName");
        }
        if (findValueInArray("Item Description", ColumnName)) {
            grid.showColumn("ItemDescription");
        }
        else {
            grid.hideColumn("ItemDescription");
        }
        if (findValueInArray("Item Category", ColumnName)) {
            grid.showColumn("FullyQualifiedCategoryName");
        }
        else {
            grid.hideColumn("FullyQualifiedCategoryName");
        }
        if (findValueInArray("Item Class", ColumnName)) {
            grid.showColumn("ItemClassName");
        }
        else {
            grid.hideColumn("ItemClassName");
        }
        if (findValueInArray("Unit of Measure", ColumnName)) {
            grid.showColumn("UnitOfMeasureName");
        }
        else {
            grid.hideColumn("UnitOfMeasureName");
        }
        if (findValueInArray("Price ($)", ColumnName)) {
            grid.showColumn("Price");
        }
        else {
            grid.hideColumn("Price");
        }
        if (findValueInArray("Taxable", ColumnName)) {
            grid.showColumn("Taxable");
        }
        else {
            grid.hideColumn("Taxable");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridCPLoadHideColumn();
});
function gridCPLoadHideColumn() {
    var _url = '/Customer/GetGridCustomerPriceSheetColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");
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
                var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");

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

    var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");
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
        var _url = '/Customer/SaveGridCustomerPriceSheetColumnDynamic';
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

function CustomerPriceSheetValidation() {
    $("#formCustProceSheet").validate({
        rules: {
            ItemCategoryId: { required: true },
            ItemClassId: { required: true },
            ItemCodeId: { required: true },
            UOMForCustomerAndVendorId: { required: true },
            Taxable: { required: true },
            ApprovedStatus: { required: true }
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

function CustPriceValidation() {
    $("#formCustPrice").validate({
        rules: {
            MarkUpPercentage: { required: true }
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


$(document).on("change", "#ItemCategoryId", function (e) {

    var itemCategory = $('#ItemCategoryId :selected').text();
    if (itemCategory.toLowerCase() == 'employee') {
        var customerId = $('#CustomerId').val();
        var _url1 = '/Customer/FillUnitofMeasure?customerId=' + customerId + '&isEmployeeCategory=' + true;
        $.ajax({
            url: _url1,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#UOMForCustomerAndVendorId").empty();
                    $("#UOMForCustomerAndVendorId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#UOMForCustomerAndVendorId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
    else {
        var customerId = $('#CustomerId').val();
        var _url1 = '/Customer/FillUnitofMeasure?customerId=' + customerId + '&isEmployeeCategory=' + false;
        $.ajax({
            url: _url1,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#UOMForCustomerAndVendorId").empty();
                    $("#UOMForCustomerAndVendorId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#UOMForCustomerAndVendorId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
});

////$(document).on("change", "#ItemClassId", function (e) {
////    var _url = '/Customer/FillItem?itemClassId=' + $(this).val();
////    $.ajax({
////        url: _url,
////        type: "Get",
////        dataType: "json",
////        traditional: true,
////        contentType: "application/json; charset=utf-8",
////        success: function (response, Status, xhr) {
////            if (response.Code == 200 && response.Data != undefined) {
////                $("#ItemCodeId").empty();
////                $("#ItemCodeId").append("<option value>-- Select --</option>");
////                if (response.Data.length > 0) {
////                    for (var i = 0; i < response.Data.length; i++) {
////                        $("#ItemCodeId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
////                    }
////                }
////            }
////        },
////        error: function () {
////        }
////    });
////});

$(document).on("focus", ".ItemIdSelect2", function (e) {
    var $this = $(this);
    // Check if Select2 is already initialized
    if (!$this.data("select2")) {

        $(this).select2({
            placeholder: "-- Select --",
            ajax: {
                url: '/Customer/GetItems',
                dataType: 'json',
                delay: 250,
                data: function (params) {
                    return {
                        searchTerm: params.term,
                        page: params.page || 1
                    };
                },
                processResults: function (data) {
                    return {
                        results: data.results,
                        pagination: {
                            more: data.pagination.more
                        }
                    };
                }
            },
            minimumInputLength: 0,
            width: 'resolve',
            dropdownParent: $('#dropdown-container'),
            templateResult: function (item) {
                // Customize how results appear in the dropdown
                if (!item.id) {
                    return item.text; // For the placeholder
                }
                const category = item.category ? item.category : ''; // Show blank if category is null
                const bundle = item.isbundle;
                return $(
                    `<div style="display: flex; justify-content: space-between;">
                                <span data-bundle="${bundle}">${item.text}</span>
                                <small class="text-muted">${category}</small>
                            </div>`
                );
            },
            templateSelection: function (item) {
                // Customize how selected item appears
                if (!item.id) {
                    return item.text; // For the placeholder
                }
                const category = item.category ? ` (${item.category})` : '';
                return `${item.text}${category}`;
            }
        });

        $this.select2("open");
    }
});

function CusPriceSheetApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    var statuscode = 2;
    var _url = '/Customer/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { cIdS: Id, status: statuscode },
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
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function CusPriceSheetReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        return;
    }
    var statuscode = 3;
    var _url = '/Customer/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { cIdS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#CustomerPriceSheetGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    if (txtReason == "" || txtReason == undefined || txtReason == null) {
        toastr.info("Please enter reject reason.", "Validation");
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
    var _url = '/Customer/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { cIdS: IdS, status: statuscode, reason: txtReason },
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
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#CustomerPriceSheetGrid').data('kendoGrid').dataSource.read();
}
function deleteCusPriceSheetRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/Customer/DeleteCustomerPriceSheet?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#CustomerPriceSheetGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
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


function CPSItemCodeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSItemCodeFilter?customerId=" + $('#CustomerId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function CPSItemDescFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSItemDescFilter?customerId=" + $('#CustomerId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function CPSItemCategoryFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSItemCategoryFilter?customerId=" + $('#CustomerId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function CPSItemClassFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSItemClassFilter?customerId=" + $('#CustomerId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function CPSUOMFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSUOMFilter?customerId=" + $('#CustomerId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function CPSTaxableFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Customer/CPSTaxableFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$('#btnImportCustPrice').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/Customer/UploadExcel";
    formData = new FormData();
    formData.append("files", $('#FileUpload')[0].files[0]);
    formData.append("CustomerPriceSheetId", $("#CustomerPriceSheetId").val());
    formData.append("CustomerId", $("#CustomerId").val());
    $('#divLoading').show(); // Ensure loader is displayed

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
                        '<th style="width:150px">Item Name</th>' +
                        //'<th style="width:150px">Item Category</th>' +
                        //'<th style="width:150px">Item Class</th>' +
                        '<th style="width:150px">Unit of Measure</th>' +
                        '<th style="width:150px">Price ($)</th>' +
                        '<th style="width:150px">Taxable</th>' +
                        '<th style="width:150px">Status</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<td>' + res.Data[i].ItemCodeName + '</td>';
                        //html += '<td>' + res.Data[i].ItemCategoryName + '</td>';
                        //html += '<td>' + res.Data[i].ItemClassName + '</td>';
                        html += '<td>' + res.Data[i].UnitOfMeasureName + '</td>';
                        html += '<td>' + res.Data[i].Price + '</td>';
                        html += '<td>' + res.Data[i].Taxable + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#CustPrice .modal-body").html(html);
                    $("#CustPrice").modal('show');
                }

                $("#CustomerPriceSheetGrid").data("kendoGrid").dataSource.read();
                $('#FileUpload').val('');
                toastr.success(res.Message, "Success");
                $('#divLoading').hide(); 
                //window.location.reload();
            } else if (res.Code == 400) {
                $('#divLoading').hide(); 
                toastr.info(res.Message, "Validation");
            } else {
                $('#divLoading').hide(); 
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            $('#divLoading').hide(); 
            toastr.success("Server get error response.", "Success");
        }
    });

});

function CustPriceexportAllPages() {
    var request = GetGridDataSourceRequest("CustomerPriceSheetGrid");
    var dataSource = $("#CustomerPriceSheetGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/Customer/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val() + "&customerId=" + $("#CustomerId").val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
