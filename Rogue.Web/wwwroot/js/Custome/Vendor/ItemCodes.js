$(document).on("click", "#btnAddPriceCost", function (e) {
    index = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/Vendor/ItemCodes/AddPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Add Price Cost");
            $("#StatusModel .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

$(document).on("click", "#btnAddVendorTaxRate", function (e) {
    indexes = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/Vendor/ItemCodes/AddVendorTaxRate';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Add Price Cost");
            $("#StatusModel .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


$(document).on("submit", "#formPriceCost", function (e) {
    PriceCostValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                //var skillsSelect = document.getElementById("UnitOfMeasureId");
                var uomSelect = document.getElementById("UOMforCustomerAndVendorId");
                var selectedText = uomSelect.options[uomSelect.selectedIndex].text;
                arr.push({ name: "UnitOfMeasureName", value: selectedText, type: "string" });
                //var VendorSelect = document.getElementById("VendorId");
                //var VenorText = VendorSelect.options[VendorSelect.selectedIndex].text;
                //arr.push({ name: "VendorName", value: VenorText, type: "string" });
                return true;
            }
        },
        success: function (res) {
            if (index != -1) {
                if (index == 0) {
                    $("#tblPriceCost > tbody > tr").eq(0).remove();
                    $("#tblPriceCost > tbody").prepend(res);
                    index = 0;
                }
                else {
                    $("#tblPriceCost tr").eq(index + 1).remove();
                    $('#tblPriceCost > tbody > tr').eq(index - 1).after(res);
                }
            }
            else {
                $('#tblPriceCost > tbody').append(res);
            }
            $("#StatusModel").modal('hide');
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });
    return false;
});

$(document).on("submit", "#formVendorTaxRate", function (e) {
    VendorTaxRateValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                var skillsSelect = document.getElementById("TaxId");
                var selectedText = skillsSelect.options[skillsSelect.selectedIndex].text;
                arr.push({ name: "TaxName", value: selectedText, type: "string" });
                //var VendorSelect = document.getElementById("VendorId");
                //var VenorText = VendorSelect.options[VendorSelect.selectedIndex].text;
                //arr.push({ name: "VendorName", value: VenorText, type: "string" });
                return true;
            }
        },
        success: function (res) {
            if (indexes != -1) {
                if (indexes == 0) {
                    $("#tblVendorTaxRate > tbody > tr").eq(0).remove();
                    $("#tblVendorTaxRate > tbody").prepend(res);
                    indexes = 0;
                }
                else {
                    $("#tblVendorTaxRate tr").eq(indexes + 1).remove();
                    $('#tblVendorTaxRate > tbody > tr').eq(indexes - 1).after(res);
                }
            }
            else {
                $('#tblVendorTaxRate > tbody').append(res);
            }
            $("#StatusModel").modal('hide');
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });
    return false;
});

function PriceCostValidation() {
    $("#formPriceCost").validate({
        rules: {
            UOMforCustomerAndVendorId: { required: true },
            Price: { required: true, min: 1 }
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

function VendorTaxRateValidation() {
    $("#formVendorTaxRate").validate({
        rules: {
            TaxId: { required: true },
            TaxRatePercentage: { required: true, min: 1 }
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

    var CurrentTab = localStorage.getItem("CurrentTab");
    if (CurrentTab != undefined && CurrentTab != "" && CurrentTab != null) {
        $(CurrentTab).trigger('click');
    }

    $('input[type=radio][name=IsCustomerRate]').change(function () {
        if ($('input[name=IsCustomerRate]:checked').val() == "True") {
            $("#PriceSheetClassCategoryId").addClass("priceSheetCatRequired");
        }
        else {
            $("#PriceSheetClassCategoryId").removeClass("priceSheetCatRequired");
        }
    });

    $("#unitOfMeasure").select2();

    $("#ItemUnitOfMeasures").change(function () {
        $(".rentalUnit").hide();
        $(".purchaseUnit").hide();
        $(".leaseUnit").hide();
        $(".salesUnit").hide();
        var ColumnName = $("#ItemUnitOfMeasures").val();
        if (ColumnName != null && ColumnName != undefined) {
            if (findValueInArray("1", ColumnName)) {
                $('#maintable td:nth-child(3),th:nth-child(2)').show();
            }
            else {
                $('#maintable td:nth-child(3),th:nth-child(2)').hide();
            }
            if (findValueInArray("2", ColumnName)) {
                $('#maintable td:nth-child(4),th:nth-child(3)').show();
            }
            else {
                $('#maintable td:nth-child(4),th:nth-child(3)').hide();
            }
            if (findValueInArray("3", ColumnName)) {
                $(".salesUnit").show();
            }
            else {
                $(".salesUnit").hide();
                $("#SalesUnitId").val("");
                $("#SalesHourlyStart").val("");
                $("#SalesHourlyEnd").val("");
                $("#SalesDailyStart").val("");
                $("#SalesDailyEnd").val("");
                $("#SalesDailyUnit").val("");
                $("#SalesWeeklyStart").val("");
                $("#SalesWeeklyEnd").val("");
                $("#SalesWeeklyUnit").val("");
                $("#SalesMonthlyStart").val("");
                $("#SalesMonthlyEnd").val("");
                $("#SalesMonthlyUnit").val("");
            }

            if (findValueInArray("4", ColumnName)) {
                $('#maintable td:nth-child(5),th:nth-child(4)').show();
            }
            else {
                $('#maintable td:nth-child(5),th:nth-child(4)').hide();
            }

            if (findValueInArray("1", ColumnName)) {
                $(".rentalUnit").show();
            }
            else {
                $(".rentalUnit").hide();
                $("#RentalUnitId").val("");
                $("#RentalHourlyStart").val("");
                $("#RentalHourlyEnd").val("");
                $("#RentalDailyStart").val("");
                $("#RentalDailyEnd").val("");
                $("#RentalDailyUnit").val("");
                $("#RentalWeeklyStart").val("");
                $("#RentalWeeklyEnd").val("");
                $("#RentalWeeklyUnit").val("");
                $("#RentalMonthlyStart").val("");
                $("#RentalMonthlyEnd").val("");
                $("#RentalMonthlyUnit").val("");
            }
            if (findValueInArray("3", ColumnName)) {
                $(".salesUnit").show();
            }
            else {
                $(".salesUnit").hide();
                $("#SalesUnitGLCodeId").val("")
                $("#SalesUnitId").val("");
                $("#SalesHourlyStart").val("");
                $("#SalesHourlyEnd").val("");
                $("#SalesDailyStart").val("");
                $("#SalesDailyEnd").val("");
                $("#SalesDailyUnit").val("");
                $("#SalesWeeklyStart").val("");
                $("#SalesWeeklyEnd").val("");
                $("#SalesWeeklyUnit").val("");
                $("#SalesMonthlyStart").val("");
                $("#SalesMonthlyEnd").val("");
                $("#SalesMonthlyUnit").val("");
            }
            if (findValueInArray("2", ColumnName)) {
                $(".purchaseUnit").show();
            }
            else {
                $(".purchaseUnit").hide();
                $("#PurchaseUnitGLCodeId").val("")
                $("#PurchaseUnitId").val("");
            }
            if (findValueInArray("4", ColumnName)) {
                $(".leaseUnit").show();
            }
            else {
                $(".leaseUnit").hide();
                $("#LeaseUnitId").val();
                $("#LeaseUnitGLCodeId").val("")
                $("#LeaseUnitMonthlyDays").val(0);
            }
        }

    });

    $("#ItemUnitOfMeasures").trigger("change");
 
    $(document).on("change", "#IsSerialNumber", function (e) {
        if ($(this).val() == 'Yes') {
            $("#SerialNumber").addClass("srlRequired");
        }
        else {
            $("#SerialNumber").removeClass("srlRequired");
        }
    });

    $(document).on("submit", "#formItemCodes", function (e) {
        if ($("#ListOfGLCodeBillable").val() != undefined && $("#ListOfGLCodeNonBillable").val() != undefined) {
            toastr.error("Please select any one GL Code!", "Error");
            return false;
        }
        ItemCodesalidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    //var customers = new Array();
                    //$("#tblCustomers TBODY TR").each(function () {
                    //    var row = $(this);
                    //    var customer = {};
                    //    customer.Name = row.find("TD").eq(0).html();
                    //    customer.Country = row.find("TD").eq(1).html();
                    //    customers.push(customer);
                    //});
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    localStorage.setItem("CurrentTab", "");
                    window.location.href = "/vendor/general#parentHorizontalTab3";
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

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

});
$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ViewVendor(id, ItemCodeId) {
    window.location.href = "ViewVendor?vendorId=" + id + "&itemCodeId=" + ItemCodeId;
}

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}

function ItemCodesalidation() {
    $("#formItemCodes").validate({
        ignore: "",
        rules: {
            ItemCodeName: { required: true },
            Status: { required: true },
            ItemCategoryId: { required: true },
            ItemDescription: { required: true },
            ItemClassId: { required: true },
            IsItAsset: { required: true },
            StockedItems: { required: true },
            IsSerialNumber: { required: true }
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

    jQuery.validator.addClassRules('srlRequired', {
        required: true
    });

    jQuery.validator.addClassRules('priceSheetCatRequired', {
        required: true
    });
}


function getParameterByName(name) {
    name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
    var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"), results = regex.exec(location.search);
    return results == null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}