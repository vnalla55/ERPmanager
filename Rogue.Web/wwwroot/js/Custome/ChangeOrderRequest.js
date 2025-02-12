$(document).ready(function () {

    $(document).on("change", "#TemplateId", function (e) {
        var TemplateId = $(this).val();
        var changeOrderId = $("#ChangeOrderId").val();
        if (TemplateId == undefined || TemplateId == '' || TemplateId == null) {
            return;
        }
        var _url = "/ChangeOrderRequest/GetTemplateData?temlateId=" + TemplateId + "&changeOrderId=" + changeOrderId;
        window.location.href = _url;
    });

    /*Employee Details*/
    $(document).on("click", "#btnAddEmployee", function (e) {

        if ($("#tblEmployee tr:last .lstEmployee").val() == '') {
            toastr.info("Please select employee.", "Validation");
            return;
        }
        if ($("#tblEmployee tr:last .employeeTitle").val() == '') {
            toastr.info("Please select employee title.", "Validation");
            return;
        }
        if ($("#tblEmployee tr:last .qty ").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditEmployee';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblEmployee').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("change", ".lstEmployee", function (e) {
        var that = this;
        var EmpId = $(that).closest("tr").find(".lstEmployee").val();
        if (EmpId == '' || EmpId == undefined) {
            $(that).closest("tr").find(".employeeTitle").val('');
            $(that).closest("tr").find(".rateType").val('');
            $(that).closest("tr").find(".rawUnitCost ").val(0.00);
            $(that).closest("tr").find(".totalCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".lblTaxAmount").text(0);
            $(that).closest("tr").find(".TaxAmount").text(0);
            $(that).closest("tr").find(".qty").text(0);
            $(that).closest("tr").find(".subTotal").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
            $(that).closest("tr").find(".rateType").empty();
            $(that).closest("tr").find(".rateType").empty();
            $(that).closest("tr").find(".rateType").append("<option value>-- Select --</option>");
            return;
        }
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,//new change 
            data: { employeeId: EmpId },
            url: '/Project/GetEmployeeTitle',
            success: function (res) {
                if (res != null && res != undefined && res.Code == 200) {
                    if (res.data.EmployeeItemId != '00000000-0000-0000-0000-000000000000')
                        $(that).closest("tr").find('.employeeTitle').val(res.data.EmployeeItemId.toUpperCase());
                }
                else {
                    $(that).closest("tr").find('.employeeTitle').val('');
                }
            },
            error: function (e) {
                $(that).closest("tr").find('.employeeTitle').val('');
            }
        });

        GetEmployeeRate(that);
    });

    $(document).on("change", ".employeeTitle", function (e) {
        var that = this;
        var employeeTitleId = $(this).closest("tr").find(".employeeTitle").val();
        if (employeeTitleId == '' || employeeTitleId == undefined) {
            $(that).closest("tr").find(".rateType").val('');
            $(that).closest("tr").find(".rawUnitCost ").val(0.00);
            $(that).closest("tr").find(".totalCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".lblTaxAmount").text(0);
            $(that).closest("tr").find(".TaxAmount").text(0);
            $(that).closest("tr").find(".qty").text(0);
            $(that).closest("tr").find(".subTotal").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
            $(that).closest("tr").find(".rateType").empty();
        }

        var isPerDiemSetting = $(this).closest('tr').find(".employeeTitle option:selected").attr("data-IsPerDiemSetting");
        if (isPerDiemSetting != "True") {
            $(that).closest("tr").find(".isPerDiemSetting").val(false);
            GetCustomerUOMForEmployee(that);

        }
        else {
            $.ajax({
                type: "GET",
                traditional: true,
                async: true,
                data: { perDiemId: employeeTitleId },
                url: '/Project/GetEmployeeTitleUnitAndPrice',
                success: function (res) {
                    if (res != null && res != undefined && res.Code == 200) {

                        $(that).closest("tr").find(".rateType").empty();
                        $(that).closest("tr").find(".rateType").append("<option value>-- Select --</option>");
                        if (res.Data.ListOfCustomer.length > 0) {
                            for (var i = 0; i < res.Data.ListOfCustomer.length; i++) {
                                $(that).closest("tr").find(".rateType").append("<option value='" + res.Data.ListOfCustomer[i].Value + "'>" + res.Data.ListOfCustomer[i].Text + "</option>");
                            }
                        }

                        $(that).closest("tr").find(".rateType").val(res.Data.UOMId.toUpperCase());
                        $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.Data.BillableRate).toFixed(2));
                        $(that).closest("tr").find(".unitPrice").val(parseFloat(res.Data.PayDiemRate).toFixed(2));
                        $(that).closest("tr").find(".qty").val(1);
                        /*GetCustomerUOMForEmployee(that);*/
                        var isPerDiemSetting = $(that).closest('tr').find(".employeeTitle option:selected").attr("data-IsPerDiemSetting");
                        if (isPerDiemSetting != "True") {
                            GetCustomerUOMForEmployee(that);
                        }
                        TotalCostCalculationForEmployee(that);
                    }
                    else {
                        $(that).closest("tr").find(".rateType").val('');
                        $(that).closest("tr").find(".rawUnitCost ").val(0.00);
                        $(that).closest("tr").find(".unitPrice ").val(0.00);
                        $(that).closest("tr").find(".lblTaxAmount").text(0.000);
                        $(that).closest("tr").find(".TaxAmount").val(0.000);
                        TotalCostCalculationForEmployee(that);
                    }
                },
                error: function (e) {
                    $(that).closest("tr").find(".rateType").val('');
                    $(that).closest("tr").find(".rawUnitCost ").val(0.00);
                    $(that).closest("tr").find(".unitPrice ").val(0.00);
                    $(that).closest("tr").find(".lblTaxAmount").text(0.000);
                    $(that).closest("tr").find(".TaxAmount").val(0.000);
                    TotalCostCalculationForEmployee(that);
                }
            });
            $(that).closest("tr").find(".isPerDiemSetting").val(true);
        }
        


    });

    /*Fleet Details*/
    $(document).on("click", "#btnAddFleet", function (e) {
        if ($("#tblFleet tr:last .lstVendor").val() == '') {
            toastr.info("Please select vendor.", "Validation");
            return;
        }
        if ($("#tblFleet tr:last .lstItem").val() == '') {
            toastr.info("Please select item code.", "Validation");
            return;
        }
        if ($("#tblFleet tr:last .lstRateType").val() == '') {
            toastr.info("Please select uom.", "Validation");
            return;
        }
        if ($("#tblFleet tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditFleet';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblFleet').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Fleet Asset Details*/
    $(document).on("click", "#btnAddFleetAssets", function (e) {
        if ($("#tblFleetAssets tr:last .lstAsset").val() == '') {
            toastr.info("Please select asset.", "Validation");
            return;
        }
        if ($("#tblFleetAssets tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditFleetAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId, tabType: "Fleet" },
            success: function (result) {
                $('#tblFleetAssets').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Equpment Detail*/
    $(document).on("click", "#btnAddEquipments", function (e) {
        if ($("#tblEquipments tr:last .lstVendor").val() == '') {
            toastr.info("Please select vendor.", "Validation");
            return;
        }
        if ($("#tblEquipments tr:last .lstItem").val() == '') {
            toastr.info("Please select item code.", "Validation");
            return;
        }
        if ($("#tblEquipments tr:last .lstRateType").val() == '') {
            toastr.info("Please select uom.", "Validation");
            return;
        }
        if ($("#tblEquipments tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditEquipment';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblEquipments').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Equpment Asset Detail*/
    $(document).on("click", "#btnEquipmentAssets", function (e) {
        if ($("#tblEquipmentAssets tr:last .lstAsset").val() == '') {
            toastr.info("Please select asset.", "Validation");
            return;
        }
        if ($("#tblEquipmentAssets tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditEquipmentAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId, tabType: "Equipment" },
            success: function (result) {
                $('#tblEquipmentAssets').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    /*Haul Detail*/
    $(document).on("click", "#btnAddHaul", function (e) {
        if ($("#tblHaul tr:last .lstVendor").val() == '') {
            toastr.info("Please select vendor.", "Validation");
            return;
        }
        if ($("#tblHaul tr:last .lstItem").val() == '') {
            toastr.info("Please select item code.", "Validation");
            return;
        }
        if ($("#tblHaul tr:last .lstRateType").val() == '') {
            toastr.info("Please select uom.", "Validation");
            return;
        }
        if ($("#tblHaul tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditHaul';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblHaul').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Haul Asset Details*/
    $(document).on("click", "#btnAddHaulAssets", function (e) {
        if ($("#tblHaulAssets tr:last .lstAsset").val() == '') {
            toastr.info("Please select asset.", "Validation");
            return;
        }
        if ($("#tblHaulAssets tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditHaulAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId, tabType: "Haul" },
            success: function (result) {
                $('#tblHaulAssets').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Service Detail*/
    $(document).on("click", "#btnAddServices", function (e) {
        if ($("#tblServices tr:last .lstVendor").val() == '') {
            toastr.info("Please select vendor.", "Validation");
            return;
        }
        if ($("#tblServices tr:last .lstItem").val() == '') {
            toastr.info("Please select item code.", "Validation");
            return;
        }
        if ($("#tblServices tr:last .lstRateType").val() == '') {
            toastr.info("Please select uom.", "Validation");
            return;
        }
        if ($("#tblServices tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditService';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblServices').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Service Asset Detail*/
    $(document).on("click", "#btnAddServiceAssets", function (e) {
        if ($("#tblServiceAssets tr:last .lstAsset").val() == '') {
            toastr.info("Please select asset.", "Validation");
            return;
        }
        if ($("#tblServiceAssets tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditServiceAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId, tabType: "Service" },
            success: function (result) {
                $('#tblServiceAssets').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Material Detail*/
    $(document).on("click", "#btnAddMaterial", function (e) {
        if ($("#tblMaterial tr:last .lstVendor").val() == '') {
            toastr.info("Please select vendor.", "Validation");
            return;
        }
        if ($("#tblMaterial tr:last .lstItem").val() == '') {
            toastr.info("Please select item code.", "Validation");
            return;
        }
        if ($("#tblMaterial tr:last .lstRateType").val() == '') {
            toastr.info("Please select uom.", "Validation");
            return;
        }
        if ($("#tblMaterial tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditMaterial';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId },
            success: function (result) {
                $('#tblMaterial').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    /*Material Asset Detail*/
    $(document).on("click", "#btnAddMaterialAssets", function (e) {
        if ($("#tblMaterialAssets tr:last .lstAsset").val() == '') {
            toastr.info("Please select asset.", "Validation");
            return;
        }
        if ($("#tblMaterialAssets tr:last .vendorQty").val() == '') {
            toastr.info("Please enter quantity.", "Validation");
            return;
        }

        var changeOrderId = $("#ChangeOrderId").val();
        var _url = '/ChangeOrderRequest/AddEditMaterialAsset';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { changeOrderId: changeOrderId, tabType: "Material" },
            success: function (result) {
                $('#tblMaterialAssets').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    $(document).on("submit", "#formChangeOrderBidJob", function (e) {
        ChangeOrderBidJobValidation();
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
                    var redirectLocation = $('#RedirectLocation').val();
                    window.location.href = "/ChangeOrderRequest/EditChangeOrderBidJobs?changeOrderId=" + res.Data + "&location=" + redirectLocation;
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

    $(document).on("change", "#BidClassId", function (e) {
        var _url = '/Project/FillBidItemDdl?bidClassId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#BidItemId").empty();
                    $("#BidItemId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#BidItemId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("click", "#tabSummary", function (e) {
        var totalCostForSummary = 0;
        var totalTaxForSummary = 0;
        var totalPriceForSummary = 0;
        var subTotalForSummary = 0;
        //var TotalTax = 0;
        //var SubTotal = 0;
        //var FstSubTotal = 0;

        //var totalCostForAssetSummary = 0;
        //var totalTaxForAssetSummary = 0;
        //var totalPriceForAssetSummary = 0;
        //var subTotalForAssetSummary = 0;

        //var AssetSubTotal = 0;
        //var AssetFstSubTotal = 0;
        ///////////// Employee ///////////////////////
        $('#tblEmployeesSumary tbody tr').html("");
        $("#tblEmployee tbody tr").each(function () {
            var row = $(this);
            var Employee = {};
            var skillsSelect = row.find("td .lstEmployee");
            var skillsETSelect = row.find("td .employeeTitle");
            var RateSelectText = row.find("td .rateType")
            Employee.Employee = skillsSelect.find(':selected').text();
            if (Employee.Employee == "" || Employee.Employee == undefined /*|| Employee.Employee == "-- Select --"*/) {
                Employee.Employee = row.find("td").eq(0).html();
                if (Employee.Employee.length > 1000) {
                    Employee.Employee = "";
                }
            }
            Employee.TitleName = skillsETSelect.find(':selected').text();
            if (Employee.TitleName == "" || Employee.TitleName == undefined) {
                Employee.TitleName = row.find("td").eq(1).html();
                if (Employee.TitleName.length > 250) {
                    Employee.TitleName = "";
                }
            }
            Employee.Hours = row.find("td .qty").val();
            if (Employee.Hours == "" || Employee.Hours == undefined) {
                Employee.Hours = row.find("td").eq(3).html();
            }

            Employee.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Employee.IsRateFromMarkup == "False") {

                Employee.RateType = RateSelectText.find(':selected').text(); /*$("td .listEmpCharges option:selected").text();*/
                if (Employee.RateType == "" || Employee.RateType == undefined /*|| Employee.RateType == "-- Select --"*/) {
                    Employee.RateType = row.find("td").eq(2).html();
                    if (Employee.RateType.length > 1000) {
                        Employee.RateType = "";
                    }
                }
                ratehtml = '<td>' + Employee.RateType + '</td>';

                Employee.rawUnitCost = row.find("td .rawUnitCost").val();
                if (Employee.rawUnitCost == "" || Employee.rawUnitCost == undefined) {
                    Employee.rawUnitCost = row.find("td").eq(4).html();
                }
                Employee.additionalCost = row.find("td .additionalCost ").val();
                if (Employee.additionalCost == "" || Employee.additionalCost == undefined) {
                    Employee.additionalCost = row.find("td").eq(5).html();
                }
                Employee.totalCost = row.find("td .totalCost").val();
                if (Employee.totalCost == "" || Employee.totalCost == undefined) {
                    Employee.totalCost = row.find("td").eq(6).html();
                }
                Employee.unitPrice = row.find("td .unitPrice").val();
                if (Employee.unitPrice == "" || Employee.unitPrice == undefined) {
                    Employee.unitPrice = row.find("td").eq(7).html();
                }
                Employee.extraMarkup = row.find("td .extraMarkup").val();
                if (Employee.extraMarkup == "" || Employee.extraMarkup == undefined) {
                    Employee.extraMarkup = row.find("td").eq(8).html();
                }
                Employee.subTotal = row.find("td .subTotal").val();
                if (Employee.subTotal == "" || Employee.subTotal == undefined) {
                    Employee.subTotal = row.find("td").eq(9).html();
                }
                Employee.totalPrice = row.find("td .totalPrice").val();
                if (Employee.totalPrice == "" || Employee.totalPrice == undefined) {
                    Employee.totalPrice = row.find("td").eq(11).html();
                }
            } else {
                Employee.rawUnitCost = row.find("td .rawUnitCost").val();
                if (Employee.rawUnitCost == "" || Employee.rawUnitCost == undefined) {
                    Employee.rawUnitCost = row.find("td").eq(3).html();
                }
                Employee.additionalCost = row.find("td .additionalCost ").val();
                if (Employee.additionalCost == "" || Employee.additionalCost == undefined) {
                    Employee.additionalCost = row.find("td").eq(4).html();
                }
                Employee.totalCost = row.find("td .totalCost").val();
                if (Employee.totalCost == "" || Employee.totalCost == undefined) {
                    Employee.totalCost = row.find("td").eq(5).html();
                }
                Employee.unitPrice = row.find("td .unitPrice").val();
                if (Employee.unitPrice == "" || Employee.unitPrice == undefined) {
                    Employee.unitPrice = row.find("td").eq(6).html();
                }
                Employee.extraMarkup = row.find("td .extraMarkup").val();
                if (Employee.extraMarkup == "" || Employee.extraMarkup == undefined) {
                    Employee.extraMarkup = row.find("td").eq(7).html();
                }
                Employee.subTotal = row.find("td .subTotal").val();
                if (Employee.subTotal == "" || Employee.subTotal == undefined) {
                    Employee.subTotal = row.find("td").eq(8).html();
                }
                Employee.totalPrice = row.find("td .totalPrice").val();
                if (Employee.totalPrice == "" || Employee.totalPrice == undefined) {
                    Employee.totalPrice = row.find("td").eq(11).html();
                }
            }

            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Employee.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Employee.Tax = '0';

            //Employee.Total = row.find("td .ttlItem").val();
            //if (Employee.Total == "" || Employee.Total == undefined) {
            //    Employee.Total = row.find("td").eq(6).html();
            //}

            var html = '';
            html = '<tr>' +
                '<td>' + Employee.Employee + '</td>' +
                '<td>' + Employee.TitleName + '</td>' +
                ratehtml +
                '<td class="text-right">' + Employee.Hours + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.rawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.additionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.totalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.unitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.extraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Employee.totalPrice).toFixed(2) + '</td>' +
                '</tr>';
            $('#tblEmployeesSumary').append(html);

            var taxAmount = 0;
            totalCostForSummary = totalCostForSummary + parseFloat(Employee.totalCost);
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Employee.totalPrice);
            subTotalForSummary = subTotalForSummary + (parseFloat(Employee.totalPrice) - taxAmount);

        });

        /////////////////// Fleet ////////////////////
        $('#tblFleetSumary tbody tr').html("");
        $("#tblFleet tbody tr").each(function () {
            var row = $(this);
            var Fleet = {};
            var skillsSelect = row.find("td .lstVendor");
            Fleet.VendorName = skillsSelect.find(':selected').text();
            if (Fleet.VendorName == "" || Fleet.VendorName == undefined /*|| Fleet.VendorName == "-- Select --"*/) {
                Fleet.VendorName = row.find("td").eq(0).html();
                if (Fleet.VendorName.length > 1000) {
                    Fleet.VendorName = "";
                }
            }

            var itemNameSelect = row.find("td .lstItem");
            Fleet.ItemName = itemNameSelect.find(':selected').text();
            if (Fleet.ItemName == "" || Fleet.ItemName == undefined /*|| Fleet.ItemName == "-- Select --"*/) {
                Fleet.ItemName = row.find("td").eq(1).html();
                if (Fleet.ItemName.length > 1000) {
                    Fleet.ItemName = "";
                }
            }

            var UOMSelect = row.find("td .lstRateType");
            Fleet.UOMName = UOMSelect.find(':selected').text();
            if (Fleet.UOMName == "" || Fleet.UOMName == undefined /*|| Fleet.UOMName == "-- Select --"*/) {
                Fleet.UOMName = row.find("td").eq(2).html();
                if (Fleet.UOMName.length > 1000) {
                    Fleet.UOMName = "";
                }
            }

            Fleet.VendorQty = row.find("td .vendorQty").val();
            if (Fleet.VendorQty == "" || Fleet.VendorQty == undefined) {
                Fleet.VendorQty = row.find("td").eq(3).html();
            }
            Fleet.RawUnitCost = row.find("td .rawUnitCost").val();
            if (Fleet.RawUnitCost == "" || Fleet.RawUnitCost == undefined) {
                Fleet.RawUnitCost = row.find("td").eq(4).html();
            }
            Fleet.AdditionalCost = row.find("td .additionalCost").val();
            if (Fleet.AdditionalCost == "" || Fleet.AdditionalCost == undefined) {
                Fleet.AdditionalCost = row.find("td").eq(5).html();
            }
            Fleet.TotalCost = row.find("td .totalCost").val();
            if (Fleet.TotalCost == "" || Fleet.TotalCost == undefined) {
                Fleet.TotalCost = row.find("td").eq(6).html();
            }

            Fleet.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Fleet.IsRateFromMarkup == "False") {

                var custUOMSelect = row.find("td .lstCustRateType ");
                Fleet.Custuom = custUOMSelect.find(':selected').text();
                if (Fleet.Custuom == "" || Fleet.Custuom == undefined /*|| Fleet.Custuom == "-- Select --"*/) {
                    Fleet.Custuom = row.find("td").eq(7).html();
                    if (Fleet.Custuom.length > 1000) {
                        Fleet.Custuom = "";
                    }
                }
                Fleet.Qty = row.find("td .qty").val();
                if (Fleet.Qty == "" || Fleet.Qty == undefined) {
                    Fleet.Qty = row.find("td").eq(8).html();
                }
                ratehtml = '<td>' + Fleet.Custuom + '</td> <td>' + Fleet.Qty + '</td>';

                Fleet.UnitPrice = row.find("td .unitPrice").val();
                if (Fleet.UnitPrice == "" || Fleet.UnitPrice == undefined) {
                    Fleet.UnitPrice = row.find("td").eq(9).html();
                }
                Fleet.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Fleet.ExtraMarkup == "" || Fleet.ExtraMarkup == undefined) {
                    Fleet.ExtraMarkup = row.find("td").eq(10).html();
                }
                Fleet.subTotal = row.find("td .subTotal").val();
                if (Fleet.subTotal == "" || Fleet.subTotal == undefined) {
                    Fleet.subTotal = row.find("td").eq(11).html();
                }
                Fleet.TotalPrice = row.find("td .totalPrice").val();
                if (Fleet.TotalPrice == "" || Fleet.TotalPrice == undefined) {
                    Fleet.TotalPrice = row.find("td").eq(13).html();
                }
            } else {
                //Fleet.Qty = row.find("td .qty").val();
                //if (Fleet.Qty == "" || Fleet.Qty == undefined) {
                //    Fleet.Qty = row.find("td").eq(7).html();
                //}
                Fleet.UnitPrice = row.find("td .unitPrice").val();
                if (Fleet.UnitPrice == "" || Fleet.UnitPrice == undefined) {
                    Fleet.UnitPrice = row.find("td").eq(7).html();
                }
                Fleet.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Fleet.ExtraMarkup == "" || Fleet.ExtraMarkup == undefined) {
                    Fleet.ExtraMarkup = row.find("td").eq(8).html();
                }
                Fleet.subTotal = row.find("td .subTotal").val();
                if (Fleet.subTotal == "" || Fleet.subTotal == undefined) {
                    Fleet.subTotal = row.find("td").eq(9).html();
                }
                Fleet.TotalPrice = row.find("td .totalPrice").val();
                if (Fleet.TotalPrice == "" || Fleet.TotalPrice == undefined) {
                    Fleet.TotalPrice = row.find("td").eq(11).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Fleet.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Fleet.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + Fleet.VendorName + '</td>' +
                '<td>' + Fleet.ItemName + '</td>' +
                '<td>' + Fleet.UOMName + '</td>' +
                '<td class="text-right">' + Fleet.VendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + Fleet.Qty + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Fleet.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblFleetSumary').append(html);

            var taxAmount = 0;
            totalCostForSummary = totalCostForSummary + parseFloat(Fleet.TotalCost);
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Fleet.TotalPrice);
            subTotalForSummary = subTotalForSummary + (parseFloat(Fleet.TotalPrice) - taxAmount);

        });

        $('#tblFleetAssetSumary tbody tr').html("");
        $("#tblFleetAssets tbody tr").each(function () {
            var row = $(this);
            var FleetAsset = {};
            var skillsSelect = row.find("td .lstAsset");
            FleetAsset.AssetName = skillsSelect.find(':selected').text();
            if (FleetAsset.AssetName == "" || FleetAsset.AssetName == undefined /*|| FleetAsset.AssetName == "-- Select --"*/) {
                FleetAsset.AssetName = row.find("td").eq(0).html();
                if (FleetAsset.AssetName.length > 1000) {
                    FleetAsset.AssetName = "";
                }
            }

            FleetAsset.vendorQty = row.find("td .vendorQty").val();
            if (FleetAsset.vendorQty == "" || FleetAsset.vendorQty == undefined) {
                FleetAsset.vendorQty = row.find("td").eq(1).html();
            }

            FleetAsset.RawUnitCost = row.find("td .rawUnitCost").val();
            if (FleetAsset.RawUnitCost == "" || FleetAsset.RawUnitCost == undefined) {
                FleetAsset.RawUnitCost = row.find("td").eq(2).html();
            }

            FleetAsset.AdditionalCost = row.find("td .additionalCost").val();
            if (FleetAsset.AdditionalCost == "" || FleetAsset.AdditionalCost == undefined) {
                FleetAsset.AdditionalCost = row.find("td").eq(3).html();
            }

            FleetAsset.TotalCost = row.find("td .totalCost").val();
            if (FleetAsset.TotalCost == "" || FleetAsset.TotalCost == undefined) {
                FleetAsset.TotalCost = row.find("td").eq(4).html();
            }
            FleetAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (FleetAsset.IsRateFromMarkup == "False") {
                var custUOMSelect = row.find("td .lstCustRateType ");
                FleetAsset.Custuom = custUOMSelect.find(':selected').text();
                if (FleetAsset.Custuom == "" || FleetAsset.Custuom == undefined /*|| FleetAsset.Custuom == "-- Select --"*/) {
                    FleetAsset.Custuom = row.find("td").eq(5).html();
                    if (FleetAsset.Custuom.length > 1000) {
                        FleetAsset.Custuom = "";
                    }
                }
                FleetAsset.AssetQty = row.find("td .qty").val();
                if (FleetAsset.AssetQty == "" || FleetAsset.AssetQty == undefined) {
                    FleetAsset.AssetQty = row.find("td").eq(6).html();
                }
                ratehtml = '<td>' + FleetAsset.Custuom + '</td> <td>' + FleetAsset.AssetQty + '</td>';


                FleetAsset.UnitPrice = row.find("td .unitPrice").val();
                if (FleetAsset.UnitPrice == "" || FleetAsset.UnitPrice == undefined) {
                    FleetAsset.UnitPrice = row.find("td").eq(7).html();
                }
                FleetAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (FleetAsset.ExtraMarkup == "" || FleetAsset.ExtraMarkup == undefined) {
                    FleetAsset.ExtraMarkup = row.find("td").eq(8).html();
                }

                FleetAsset.subTotal = row.find("td .subTotal").val();
                if (FleetAsset.subTotal == "" || FleetAsset.subTotal == undefined) {
                    FleetAsset.subTotal = row.find("td").eq(9).html();
                }

                FleetAsset.TotalPrice = row.find("td .totalPrice").val();
                if (FleetAsset.TotalPrice == "" || FleetAsset.TotalPrice == undefined) {
                    FleetAsset.TotalPrice = row.find("td").eq(11).html();
                }

            } else {
                //FleetAsset.AssetQty = row.find("td .qty").val();
                //if (FleetAsset.AssetQty == "" || FleetAsset.AssetQty == undefined) {
                //    FleetAsset.AssetQty = row.find("td").eq(5).html();
                //}

                FleetAsset.UnitPrice = row.find("td .unitPrice").val();
                if (FleetAsset.UnitPrice == "" || FleetAsset.UnitPrice == undefined) {
                    FleetAsset.UnitPrice = row.find("td").eq(5).html();
                }
                FleetAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (FleetAsset.ExtraMarkup == "" || FleetAsset.ExtraMarkup == undefined) {
                    FleetAsset.ExtraMarkup = row.find("td").eq(6).html();
                }

                FleetAsset.subTotal = row.find("td .subTotal").val();
                if (FleetAsset.subTotal == "" || FleetAsset.subTotal == undefined) {
                    FleetAsset.subTotal = row.find("td").eq(7).html();
                }

                FleetAsset.TotalPrice = row.find("td .totalPrice").val();
                if (FleetAsset.TotalPrice == "" || FleetAsset.TotalPrice == undefined) {
                    FleetAsset.TotalPrice = row.find("td").eq(9).html();
                }
            }
            //var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                FleetAsset.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                //rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                FleetAsset.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + FleetAsset.AssetName + '</td>' +
                '<td class="text-right">' + FleetAsset.vendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + FleetAsset.AssetQty + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(FleetAsset.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblFleetAssetSumary').append(html);

            //var taxAmount = 0;
            //totalCostForAssetSummary = totalCostForAssetSummary + parseFloat(FleetAsset.TotalCost);
            //if (row.find(".IsTaxApply").is(":checked")) {
            //    totalTaxForAssetSummary = totalTaxForAssetSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //    taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //}
            //totalPriceForAssetSummary = totalPriceForAssetSummary + parseFloat(FleetAsset.TotalPrice);
            //subTotalForAssetSummary = subTotalForAssetSummary + (parseFloat(FleetAsset.TotalPrice) - taxAmount);

            var taxAmount = 0;
            totalCostForSummary = totalCostForSummary + parseFloat(FleetAsset.TotalCost);
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(FleetAsset.TotalPrice);
            subTotalForSummary = subTotalForSummary + (parseFloat(FleetAsset.TotalPrice) - taxAmount);

        });

        /////////////////// Equipment ////////////////////
        $('#tblEquipmentsSumary tbody tr').html("");
        $("#tblEquipments tbody tr").each(function () {
            var row = $(this);
            var Equipments = {};
            var skillsSelect = row.find("td .lstVendor");
            Equipments.VendorName = skillsSelect.find(':selected').text();
            if (Equipments.VendorName == "" || Equipments.VendorName == undefined /*|| Equipments.VendorName == "-- Select --"*/) {
                Equipments.VendorName = row.find("td").eq(0).html();
                if (Equipments.VendorName.length > 1000) {
                    Equipments.VendorName = "";
                }
            }

            var itemNameSelect = row.find("td .lstItem");
            Equipments.ItemName = itemNameSelect.find(':selected').text();
            if (Equipments.ItemName == "" || Equipments.ItemName == undefined /*|| Equipments.ItemName == "-- Select --"*/) {
                Equipments.ItemName = row.find("td").eq(1).html();
                if (Equipments.ItemName.length > 1000) {
                    Equipments.ItemName = "";
                }
            }

            var UOMSelect = row.find("td .lstRateType");
            Equipments.UOMName = UOMSelect.find(':selected').text();
            if (Equipments.UOMName == "" || Equipments.UOMName == undefined /*|| Equipments.UOMName == "-- Select --"*/) {
                Equipments.UOMName = row.find("td").eq(2).html();
                if (Equipments.UOMName.length > 1000) {
                    Equipments.UOMName = "";
                }
            }

            Equipments.VendorQty = row.find("td .vendorQty").val();
            if (Equipments.VendorQty == "" || Equipments.VendorQty == undefined) {
                Equipments.VendorQty = row.find("td").eq(3).html();
            }
            Equipments.RawUnitCost = row.find("td .rawUnitCost").val();
            if (Equipments.RawUnitCost == "" || Equipments.RawUnitCost == undefined) {
                Equipments.RawUnitCost = row.find("td").eq(4).html();
            }
            Equipments.AdditionalCost = row.find("td .additionalCost").val();
            if (Equipments.AdditionalCost == "" || Equipments.AdditionalCost == undefined) {
                Equipments.AdditionalCost = row.find("td").eq(5).html();
            }
            Equipments.TotalCost = row.find("td .totalCost").val();
            if (Equipments.TotalCost == "" || Equipments.TotalCost == undefined) {
                Equipments.TotalCost = row.find("td").eq(6).html();
            }

            Equipments.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Equipments.IsRateFromMarkup == "False") {

                var custUOMSelect = row.find("td .lstCustRateType ");
                Equipments.Custuom = custUOMSelect.find(':selected').text();
                if (Equipments.Custuom == "" || Equipments.Custuom == undefined /*|| Equipments.Custuom == "-- Select --"*/) {
                    Equipments.Custuom = row.find("td").eq(7).html();
                    if (Equipments.Custuom.length > 1000) {
                        Equipments.Custuom = "";
                    }
                }
                Equipments.Qty = row.find("td .qty").val();
                if (Equipments.Qty == "" || Equipments.Qty == undefined) {
                    Equipments.Qty = row.find("td").eq(8).html();
                }
                ratehtml = '<td>' + Equipments.Custuom + '</td> <td>' + Equipments.Qty + '</td>';

                Equipments.UnitPrice = row.find("td .unitPrice").val();
                if (Equipments.UnitPrice == "" || Equipments.UnitPrice == undefined) {
                    Equipments.UnitPrice = row.find("td").eq(9).html();
                }
                Equipments.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Equipments.ExtraMarkup == "" || Equipments.ExtraMarkup == undefined) {
                    Equipments.ExtraMarkup = row.find("td").eq(10).html();
                }
                Equipments.subTotal = row.find("td .subTotal").val();
                if (Equipments.subTotal == "" || Equipments.subTotal == undefined) {
                    Equipments.subTotal = row.find("td").eq(11).html();
                }
                Equipments.TotalPrice = row.find("td .totalPrice").val();
                if (Equipments.TotalPrice == "" || Equipments.TotalPrice == undefined) {
                    Equipments.TotalPrice = row.find("td").eq(13).html();
                }
            } else {
                //Equipments.Qty = row.find("td .qty").val();
                //if (Equipments.Qty == "" || Equipments.Qty == undefined) {
                //    Equipments.Qty = row.find("td").eq(7).html();
                //}
                Equipments.UnitPrice = row.find("td .unitPrice").val();
                if (Equipments.UnitPrice == "" || Equipments.UnitPrice == undefined) {
                    Equipments.UnitPrice = row.find("td").eq(7).html();
                }
                Equipments.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Equipments.ExtraMarkup == "" || Equipments.ExtraMarkup == undefined) {
                    Equipments.ExtraMarkup = row.find("td").eq(8).html();
                }
                Equipments.subTotal = row.find("td .subTotal").val();
                if (Equipments.subTotal == "" || Equipments.subTotal == undefined) {
                    Equipments.subTotal = row.find("td").eq(9).html();
                }
                Equipments.TotalPrice = row.find("td .totalPrice").val();
                if (Equipments.TotalPrice == "" || Equipments.TotalPrice == undefined) {
                    Equipments.TotalPrice = row.find("td").eq(11).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Equipments.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Equipments.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + Equipments.VendorName + '</td>' +
                '<td>' + Equipments.ItemName + '</td>' +
                '<td>' + Equipments.UOMName + '</td>' +
                '<td class="text-right">' + Equipments.VendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + Equipments.Qty + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Equipments.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblEquipmentsSumary').append(html);

            totalCostForSummary = totalCostForSummary + parseFloat(Equipments.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Equipments.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((Equipments.TotalPrice) - taxAmount);
        });

        $('#tblEquipmentsAssetSumary tbody tr').html("");
        $("#tblEquipmentAssets tbody tr").each(function () {
            var row = $(this);
            var EquipmentAsset = {};
            var skillsSelect = row.find("td .lstAsset");
            EquipmentAsset.AssetName = skillsSelect.find(':selected').text();
            if (EquipmentAsset.AssetName == "" || EquipmentAsset.AssetName == undefined /*|| EquipmentAsset.AssetName == "-- Select --"*/) {
                EquipmentAsset.AssetName = row.find("td").eq(0).html();
                if (EquipmentAsset.AssetName.length > 1000) {
                    EquipmentAsset.AssetName = "";
                }
            }

            EquipmentAsset.vendorQty = row.find("td .vendorQty").val();
            if (EquipmentAsset.vendorQty == "" || EquipmentAsset.vendorQty == undefined) {
                EquipmentAsset.vendorQty = row.find("td").eq(1).html();
            }

            EquipmentAsset.RawUnitCost = row.find("td .rawUnitCost").val();
            if (EquipmentAsset.RawUnitCost == "" || EquipmentAsset.RawUnitCost == undefined) {
                EquipmentAsset.RawUnitCost = row.find("td").eq(2).html();
            }

            EquipmentAsset.AdditionalCost = row.find("td .additionalCost").val();
            if (EquipmentAsset.AdditionalCost == "" || EquipmentAsset.AdditionalCost == undefined) {
                EquipmentAsset.AdditionalCost = row.find("td").eq(3).html();
            }

            EquipmentAsset.TotalCost = row.find("td .totalCost").val();
            if (EquipmentAsset.TotalCost == "" || EquipmentAsset.TotalCost == undefined) {
                EquipmentAsset.TotalCost = row.find("td").eq(4).html();
            }
            EquipmentAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (EquipmentAsset.IsRateFromMarkup == "False") {
                var custUOMSelect = row.find("td .lstCustRateType ");
                EquipmentAsset.Custuom = custUOMSelect.find(':selected').text();
                if (EquipmentAsset.Custuom == "" || EquipmentAsset.Custuom == undefined /*|| EquipmentAsset.Custuom == "-- Select --"*/) {
                    EquipmentAsset.Custuom = row.find("td").eq(5).html();
                    if (EquipmentAsset.Custuom.length > 1000) {
                        EquipmentAsset.Custuom = "";
                    }
                }
                EquipmentAsset.AssetQty = row.find("td .qty").val();
                if (EquipmentAsset.AssetQty == "" || EquipmentAsset.AssetQty == undefined) {
                    EquipmentAsset.AssetQty = row.find("td").eq(6).html();
                }
                ratehtml = '<td>' + EquipmentAsset.Custuom + '</td> <td>' + EquipmentAsset.AssetQty + '</td>';


                EquipmentAsset.UnitPrice = row.find("td .unitPrice").val();
                if (EquipmentAsset.UnitPrice == "" || EquipmentAsset.UnitPrice == undefined) {
                    EquipmentAsset.UnitPrice = row.find("td").eq(7).html();
                }
                EquipmentAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (EquipmentAsset.ExtraMarkup == "" || EquipmentAsset.ExtraMarkup == undefined) {
                    EquipmentAsset.ExtraMarkup = row.find("td").eq(8).html();
                }

                EquipmentAsset.subTotal = row.find("td .subTotal").val();
                if (EquipmentAsset.subTotal == "" || EquipmentAsset.subTotal == undefined) {
                    EquipmentAsset.subTotal = row.find("td").eq(9).html();
                }

                EquipmentAsset.TotalPrice = row.find("td .totalPrice").val();
                if (EquipmentAsset.TotalPrice == "" || EquipmentAsset.TotalPrice == undefined) {
                    EquipmentAsset.TotalPrice = row.find("td").eq(11).html();
                }

            } else {
                //EquipmentAsset.AssetQty = row.find("td .qty").val();
                //if (EquipmentAsset.AssetQty == "" || EquipmentAsset.AssetQty == undefined) {
                //    EquipmentAsset.AssetQty = row.find("td").eq(5).html();
                //}

                EquipmentAsset.UnitPrice = row.find("td .unitPrice").val();
                if (EquipmentAsset.UnitPrice == "" || EquipmentAsset.UnitPrice == undefined) {
                    EquipmentAsset.UnitPrice = row.find("td").eq(5).html();
                }
                EquipmentAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (EquipmentAsset.ExtraMarkup == "" || EquipmentAsset.ExtraMarkup == undefined) {
                    EquipmentAsset.ExtraMarkup = row.find("td").eq(6).html();
                }

                EquipmentAsset.subTotal = row.find("td .subTotal").val();
                if (EquipmentAsset.subTotal == "" || EquipmentAsset.subTotal == undefined) {
                    EquipmentAsset.subTotal = row.find("td").eq(7).html();
                }

                EquipmentAsset.TotalPrice = row.find("td .totalPrice").val();
                if (EquipmentAsset.TotalPrice == "" || EquipmentAsset.TotalPrice == undefined) {
                    EquipmentAsset.TotalPrice = row.find("td").eq(9).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                EquipmentAsset.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                EquipmentAsset.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + EquipmentAsset.AssetName + '</td>' +
                '<td class="text-right">' + EquipmentAsset.vendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + EquipmentAsset.AssetQty + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(EquipmentAsset.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblEquipmentsAssetSumary').append(html);

            //totalCostForAssetSummary = totalCostForAssetSummary + parseFloat(EquipmentAsset.TotalCost);
            //var taxAmount = 0;
            //if (row.find(".IsTaxApply").is(":checked")) {
            //    totalTaxForAssetSummary = totalTaxForAssetSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //    taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //}
            //totalPriceForAssetSummary = totalPriceForAssetSummary + parseFloat(EquipmentAsset.TotalPrice);
            //subTotalForAssetSummary = subTotalForAssetSummary + (parseFloat(EquipmentAsset.TotalPrice) - taxAmount);

            totalCostForSummary = totalCostForSummary + parseFloat(EquipmentAsset.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(EquipmentAsset.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((EquipmentAsset.TotalPrice) - taxAmount);

        });

        /////////////////// Haul ////////////////////
        $('#tblHaulSumary tbody tr').html("");
        $("#tblHaul tbody tr").each(function () {
            var row = $(this);
            var Haul = {};
            var skillsSelect = row.find("td .lstVendor");
            Haul.VendorName = skillsSelect.find(':selected').text();
            if (Haul.VendorName == "" || Haul.VendorName == undefined /*|| Haul.VendorName == "-- Select --"*/) {
                Haul.VendorName = row.find("td").eq(0).html();
                if (Haul.VendorName.length > 1000) {
                    Haul.VendorName = "";
                }
            }

            var itemNameSelect = row.find("td .lstItem");
            Haul.ItemName = itemNameSelect.find(':selected').text();
            if (Haul.ItemName == "" || Haul.ItemName == undefined /*|| Haul.ItemName == "-- Select --"*/) {
                Haul.ItemName = row.find("td").eq(1).html();
                if (Haul.ItemName.length > 1000) {
                    Haul.ItemName = "";
                }
            }

            var UOMSelect = row.find("td .lstRateType");
            Haul.UOMName = UOMSelect.find(':selected').text();
            if (Haul.UOMName == "" || Haul.UOMName == undefined /*|| Haul.UOMName == "-- Select --"*/) {
                Haul.UOMName = row.find("td").eq(2).html();
                if (Haul.UOMName.length > 1000) {
                    Haul.UOMName = "";
                }
            }

            Haul.VendorQty = row.find("td .vendorQty").val();
            if (Haul.VendorQty == "" || Haul.VendorQty == undefined) {
                Haul.VendorQty = row.find("td").eq(3).html();
            }
            Haul.RawUnitCost = row.find("td .rawUnitCost").val();
            if (Haul.RawUnitCost == "" || Haul.RawUnitCost == undefined) {
                Haul.RawUnitCost = row.find("td").eq(4).html();
            }
            Haul.AdditionalCost = row.find("td .additionalCost").val();
            if (Haul.AdditionalCost == "" || Haul.AdditionalCost == undefined) {
                Haul.AdditionalCost = row.find("td").eq(5).html();
            }
            Haul.TotalCost = row.find("td .totalCost").val();
            if (Haul.TotalCost == "" || Haul.TotalCost == undefined) {
                Haul.TotalCost = row.find("td").eq(6).html();
            }

            Haul.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Haul.IsRateFromMarkup == "False") {

                var custUOMSelect = row.find("td .lstCustRateType ");
                Haul.Custuom = custUOMSelect.find(':selected').text();
                if (Haul.Custuom == "" || Haul.Custuom == undefined /*|| Haul.Custuom == "-- Select --"*/) {
                    Haul.Custuom = row.find("td").eq(7).html();
                    if (Haul.Custuom.length > 1000) {
                        Haul.Custuom = "";
                    }
                }
                Haul.Qty = row.find("td .qty").val();
                if (Haul.Qty == "" || Haul.Qty == undefined) {
                    Haul.Qty = row.find("td").eq(8).html();
                }
                ratehtml = '<td>' + Haul.Custuom + '</td> <td>' + Haul.Qty + '</td>';

                Haul.UnitPrice = row.find("td .unitPrice").val();
                if (Haul.UnitPrice == "" || Haul.UnitPrice == undefined) {
                    Haul.UnitPrice = row.find("td").eq(9).html();
                }
                Haul.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Haul.ExtraMarkup == "" || Haul.ExtraMarkup == undefined) {
                    Haul.ExtraMarkup = row.find("td").eq(10).html();
                }
                Haul.subTotal = row.find("td .subTotal").val();
                if (Haul.subTotal == "" || Haul.subTotal == undefined) {
                    Haul.subTotal = row.find("td").eq(11).html();
                }
                Haul.TotalPrice = row.find("td .totalPrice").val();
                if (Haul.TotalPrice == "" || Haul.TotalPrice == undefined) {
                    Haul.TotalPrice = row.find("td").eq(13).html();
                }
            } else {
                //Haul.Qty = row.find("td .qty").val();
                //if (Haul.Qty == "" || Haul.Qty == undefined) {
                //    Haul.Qty = row.find("td").eq(7).html();
                //}
                Haul.UnitPrice = row.find("td .unitPrice").val();
                if (Haul.UnitPrice == "" || Haul.UnitPrice == undefined) {
                    Haul.UnitPrice = row.find("td").eq(7).html();
                }
                Haul.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Haul.ExtraMarkup == "" || Haul.ExtraMarkup == undefined) {
                    Haul.ExtraMarkup = row.find("td").eq(8).html();
                }
                Haul.subTotal = row.find("td .subTotal").val();
                if (Haul.subTotal == "" || Haul.subTotal == undefined) {
                    Haul.subTotal = row.find("td").eq(9).html();
                }
                Haul.TotalPrice = row.find("td .totalPrice").val();
                if (Haul.TotalPrice == "" || Haul.TotalPrice == undefined) {
                    Haul.TotalPrice = row.find("td").eq(11).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Haul.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Haul.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + Haul.VendorName + '</td>' +
                '<td>' + Haul.ItemName + '</td>' +
                '<td>' + Haul.UOMName + '</td>' +
                '<td class="text-right">' + Haul.VendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + Haul.Qty + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Haul.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblHaulSumary').append(html);

            totalCostForSummary = totalCostForSummary + parseFloat(Haul.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Haul.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((Haul.TotalPrice) - taxAmount);
        });

        $('#tblHaulAssetSumary tbody tr').html("");
        $("#tblHaulAssets tbody tr").each(function () {
            var row = $(this);
            var HaulAsset = {};
            var skillsSelect = row.find("td .lstAsset");
            HaulAsset.AssetName = skillsSelect.find(':selected').text();
            if (HaulAsset.AssetName == "" || HaulAsset.AssetName == undefined /*|| HaulAsset.AssetName == "-- Select --"*/) {
                HaulAsset.AssetName = row.find("td").eq(0).html();
                if (HaulAsset.AssetName.length > 1000) {
                    HaulAsset.AssetName = "";
                }
            }

            HaulAsset.vendorQty = row.find("td .vendorQty").val();
            if (HaulAsset.vendorQty == "" || HaulAsset.vendorQty == undefined) {
                HaulAsset.vendorQty = row.find("td").eq(1).html();
            }

            HaulAsset.RawUnitCost = row.find("td .rawUnitCost").val();
            if (HaulAsset.RawUnitCost == "" || HaulAsset.RawUnitCost == undefined) {
                HaulAsset.RawUnitCost = row.find("td").eq(2).html();
            }

            HaulAsset.AdditionalCost = row.find("td .additionalCost").val();
            if (HaulAsset.AdditionalCost == "" || HaulAsset.AdditionalCost == undefined) {
                HaulAsset.AdditionalCost = row.find("td").eq(3).html();
            }

            HaulAsset.TotalCost = row.find("td .totalCost").val();
            if (HaulAsset.TotalCost == "" || HaulAsset.TotalCost == undefined) {
                HaulAsset.TotalCost = row.find("td").eq(4).html();
            }
            HaulAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (HaulAsset.IsRateFromMarkup == "False") {
                var custUOMSelect = row.find("td .lstCustRateType ");
                HaulAsset.Custuom = custUOMSelect.find(':selected').text();
                if (HaulAsset.Custuom == "" || HaulAsset.Custuom == undefined /*|| HaulAsset.Custuom == "-- Select --"*/) {
                    HaulAsset.Custuom = row.find("td").eq(5).html();
                    if (HaulAsset.Custuom.length > 1000) {
                        HaulAsset.Custuom = "";
                    }
                }
                HaulAsset.AssetQty = row.find("td .qty").val();
                if (HaulAsset.AssetQty == "" || HaulAsset.AssetQty == undefined) {
                    HaulAsset.AssetQty = row.find("td").eq(6).html();
                }
                ratehtml = '<td>' + HaulAsset.Custuom + '</td> <td>' + HaulAsset.AssetQty + '</td>';


                HaulAsset.UnitPrice = row.find("td .unitPrice").val();
                if (HaulAsset.UnitPrice == "" || HaulAsset.UnitPrice == undefined) {
                    HaulAsset.UnitPrice = row.find("td").eq(7).html();
                }
                HaulAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (HaulAsset.ExtraMarkup == "" || HaulAsset.ExtraMarkup == undefined) {
                    HaulAsset.ExtraMarkup = row.find("td").eq(8).html();
                }

                HaulAsset.subTotal = row.find("td .subTotal").val();
                if (HaulAsset.subTotal == "" || HaulAsset.subTotal == undefined) {
                    HaulAsset.subTotal = row.find("td").eq(9).html();
                }

                HaulAsset.TotalPrice = row.find("td .totalPrice").val();
                if (HaulAsset.TotalPrice == "" || HaulAsset.TotalPrice == undefined) {
                    HaulAsset.TotalPrice = row.find("td").eq(11).html();
                }

            } else {
                //HaulAsset.AssetQty = row.find("td .qty").val();
                //if (HaulAsset.AssetQty == "" || HaulAsset.AssetQty == undefined) {
                //    HaulAsset.AssetQty = row.find("td").eq(5).html();
                //}

                HaulAsset.UnitPrice = row.find("td .unitPrice").val();
                if (HaulAsset.UnitPrice == "" || HaulAsset.UnitPrice == undefined) {
                    HaulAsset.UnitPrice = row.find("td").eq(5).html();
                }
                HaulAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (HaulAsset.ExtraMarkup == "" || HaulAsset.ExtraMarkup == undefined) {
                    HaulAsset.ExtraMarkup = row.find("td").eq(6).html();
                }

                HaulAsset.subTotal = row.find("td .subTotal").val();
                if (HaulAsset.subTotal == "" || HaulAsset.subTotal == undefined) {
                    HaulAsset.subTotal = row.find("td").eq(7).html();
                }

                HaulAsset.TotalPrice = row.find("td .totalPrice").val();
                if (HaulAsset.TotalPrice == "" || HaulAsset.TotalPrice == undefined) {
                    HaulAsset.TotalPrice = row.find("td").eq(9).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                HaulAsset.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                HaulAsset.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + HaulAsset.AssetName + '</td>' +
                '<td class="text-right">' + HaulAsset.vendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + HaulAsset.AssetQty + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(HaulAsset.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblHaulAssetSumary').append(html);

            //totalCostForAssetSummary = totalCostForAssetSummary + parseFloat(HaulAsset.TotalCost);
            //var taxAmount = 0;
            //if (row.find(".IsTaxApply").is(":checked")) {
            //    totalTaxForAssetSummary = totalTaxForAssetSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //    taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //}
            //totalPriceForAssetSummary = totalPriceForAssetSummary + parseFloat(HaulAsset.TotalPrice);
            //subTotalForAssetSummary = subTotalForAssetSummary + (parseFloat(HaulAsset.TotalPrice) - taxAmount);

            totalCostForSummary = totalCostForSummary + parseFloat(HaulAsset.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(HaulAsset.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((HaulAsset.TotalPrice) - taxAmount);

        });

        /////////////////// Services ////////////////////
        $('#tblServicesSumary tbody tr').html("");
        $("#tblServices tbody tr").each(function () {
            var row = $(this);
            var Service = {};
            var skillsSelect = row.find("td .lstVendor");
            Service.VendorName = skillsSelect.find(':selected').text();
            if (Service.VendorName == "" || Service.VendorName == undefined /*|| Service.VendorName == "-- Select --"*/) {
                Service.VendorName = row.find("td").eq(0).html();
                if (Service.VendorName.length > 1000) {
                    Service.VendorName = "";
                }
            }

            var itemNameSelect = row.find("td .lstItem");
            Service.ItemName = itemNameSelect.find(':selected').text();
            if (Service.ItemName == "" || Service.ItemName == undefined /*|| Service.ItemName == "-- Select --"*/) {
                Service.ItemName = row.find("td").eq(1).html();
                if (Service.ItemName.length > 1000) {
                    Service.ItemName = "";
                }
            }

            var UOMSelect = row.find("td .lstRateType");
            Service.UOMName = UOMSelect.find(':selected').text();
            if (Service.UOMName == "" || Service.UOMName == undefined /*|| Service.UOMName == "-- Select --"*/) {
                Service.UOMName = row.find("td").eq(2).html();
                if (Service.UOMName.length > 1000) {
                    Service.UOMName = "";
                }
            }

            Service.VendorQty = row.find("td .vendorQty").val();
            if (Service.VendorQty == "" || Service.VendorQty == undefined) {
                Service.VendorQty = row.find("td").eq(3).html();
            }
            Service.RawUnitCost = row.find("td .rawUnitCost").val();
            if (Service.RawUnitCost == "" || Service.RawUnitCost == undefined) {
                Service.RawUnitCost = row.find("td").eq(4).html();
            }
            Service.AdditionalCost = row.find("td .additionalCost").val();
            if (Service.AdditionalCost == "" || Service.AdditionalCost == undefined) {
                Service.AdditionalCost = row.find("td").eq(5).html();
            }
            Service.TotalCost = row.find("td .totalCost").val();
            if (Service.TotalCost == "" || Service.TotalCost == undefined) {
                Service.TotalCost = row.find("td").eq(6).html();
            }

            Service.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Service.IsRateFromMarkup == "False") {

                var custUOMSelect = row.find("td .lstCustRateType ");
                Service.Custuom = custUOMSelect.find(':selected').text();
                if (Service.Custuom == "" || Service.Custuom == undefined /*|| Service.Custuom == "-- Select --"*/) {
                    Service.Custuom = row.find("td").eq(7).html();
                    if (Service.Custuom.length > 1000) {
                        Service.Custuom = "";
                    }
                }
                Service.Qty = row.find("td .qty").val();
                if (Service.Qty == "" || Service.Qty == undefined) {
                    Service.Qty = row.find("td").eq(8).html();
                }
                ratehtml = '<td>' + Service.Custuom + '</td> <td>' + Service.Qty + '</td>';

                Service.UnitPrice = row.find("td .unitPrice").val();
                if (Service.UnitPrice == "" || Service.UnitPrice == undefined) {
                    Service.UnitPrice = row.find("td").eq(9).html();
                }
                Service.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Service.ExtraMarkup == "" || Service.ExtraMarkup == undefined) {
                    Service.ExtraMarkup = row.find("td").eq(10).html();
                }
                Service.subTotal = row.find("td .subTotal").val();
                if (Service.subTotal == "" || Service.subTotal == undefined) {
                    Service.subTotal = row.find("td").eq(11).html();
                }
                Service.TotalPrice = row.find("td .totalPrice").val();
                if (Service.TotalPrice == "" || Service.TotalPrice == undefined) {
                    Service.TotalPrice = row.find("td").eq(13).html();
                }
            } else {
                //Service.Qty = row.find("td .qty").val();
                //if (Service.Qty == "" || Service.Qty == undefined) {
                //    Service.Qty = row.find("td").eq(7).html();
                //}
                Service.UnitPrice = row.find("td .unitPrice").val();
                if (Service.UnitPrice == "" || Service.UnitPrice == undefined) {
                    Service.UnitPrice = row.find("td").eq(7).html();
                }
                Service.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Service.ExtraMarkup == "" || Service.ExtraMarkup == undefined) {
                    Service.ExtraMarkup = row.find("td").eq(8).html();
                }
                Service.subTotal = row.find("td .subTotal").val();
                if (Service.subTotal == "" || Service.subTotal == undefined) {
                    Service.subTotal = row.find("td").eq(9).html();
                }
                Service.TotalPrice = row.find("td .totalPrice").val();
                if (Service.TotalPrice == "" || Service.TotalPrice == undefined) {
                    Service.TotalPrice = row.find("td").eq(11).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Service.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Service.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + Service.VendorName + '</td>' +
                '<td>' + Service.ItemName + '</td>' +
                '<td>' + Service.UOMName + '</td>' +
                '<td class="text-right">' + Service.VendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(Service.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + Service.Qty + '</td>' +
                '<td class="text-right">' + parseFloat(Service.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Service.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblServicesSumary').append(html);

            totalCostForSummary = totalCostForSummary + parseFloat(Service.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Service.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((Service.TotalPrice) - taxAmount);
        });

        $('#tblServicesAssetSumary tbody tr').html("");
        $("#tblServiceAssets tbody tr").each(function () {
            var row = $(this);
            var ServiceAsset = {};
            var skillsSelect = row.find("td .lstAsset");
            ServiceAsset.AssetName = skillsSelect.find(':selected').text();
            if (ServiceAsset.AssetName == "" || ServiceAsset.AssetName == undefined /*|| ServiceAsset.AssetName == "-- Select --"*/) {
                ServiceAsset.AssetName = row.find("td").eq(0).html();
                if (ServiceAsset.AssetName.length > 1000) {
                    ServiceAsset.AssetName = "";
                }
            }

            ServiceAsset.vendorQty = row.find("td .vendorQty").val();
            if (ServiceAsset.vendorQty == "" || ServiceAsset.vendorQty == undefined) {
                ServiceAsset.vendorQty = row.find("td").eq(1).html();
            }

            ServiceAsset.RawUnitCost = row.find("td .rawUnitCost").val();
            if (ServiceAsset.RawUnitCost == "" || ServiceAsset.RawUnitCost == undefined) {
                ServiceAsset.RawUnitCost = row.find("td").eq(2).html();
            }

            ServiceAsset.AdditionalCost = row.find("td .additionalCost").val();
            if (ServiceAsset.AdditionalCost == "" || ServiceAsset.AdditionalCost == undefined) {
                ServiceAsset.AdditionalCost = row.find("td").eq(3).html();
            }

            ServiceAsset.TotalCost = row.find("td .totalCost").val();
            if (ServiceAsset.TotalCost == "" || ServiceAsset.TotalCost == undefined) {
                ServiceAsset.TotalCost = row.find("td").eq(4).html();
            }
            ServiceAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (ServiceAsset.IsRateFromMarkup == "False") {
                var custUOMSelect = row.find("td .lstCustRateType ");
                ServiceAsset.Custuom = custUOMSelect.find(':selected').text();
                if (ServiceAsset.Custuom == "" || ServiceAsset.Custuom == undefined /*|| ServiceAsset.Custuom == "-- Select --"*/) {
                    ServiceAsset.Custuom = row.find("td").eq(5).html();
                    if (ServiceAsset.Custuom.length > 1000) {
                        ServiceAsset.Custuom = "";
                    }
                }
                ServiceAsset.AssetQty = row.find("td .qty").val();
                if (ServiceAsset.AssetQty == "" || ServiceAsset.AssetQty == undefined) {
                    ServiceAsset.AssetQty = row.find("td").eq(6).html();
                }
                ratehtml = '<td>' + ServiceAsset.Custuom + '</td> <td>' + ServiceAsset.AssetQty + '</td>';


                ServiceAsset.UnitPrice = row.find("td .unitPrice").val();
                if (ServiceAsset.UnitPrice == "" || ServiceAsset.UnitPrice == undefined) {
                    ServiceAsset.UnitPrice = row.find("td").eq(7).html();
                }
                ServiceAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (ServiceAsset.ExtraMarkup == "" || ServiceAsset.ExtraMarkup == undefined) {
                    ServiceAsset.ExtraMarkup = row.find("td").eq(8).html();
                }

                ServiceAsset.subTotal = row.find("td .subTotal").val();
                if (ServiceAsset.subTotal == "" || ServiceAsset.subTotal == undefined) {
                    ServiceAsset.subTotal = row.find("td").eq(9).html();
                }

                ServiceAsset.TotalPrice = row.find("td .totalPrice").val();
                if (ServiceAsset.TotalPrice == "" || ServiceAsset.TotalPrice == undefined) {
                    ServiceAsset.TotalPrice = row.find("td").eq(11).html();
                }

            } else {
                //ServiceAsset.AssetQty = row.find("td .qty").val();
                //if (ServiceAsset.AssetQty == "" || ServiceAsset.AssetQty == undefined) {
                //    ServiceAsset.AssetQty = row.find("td").eq(5).html();
                //}

                ServiceAsset.UnitPrice = row.find("td .unitPrice").val();
                if (ServiceAsset.UnitPrice == "" || ServiceAsset.UnitPrice == undefined) {
                    ServiceAsset.UnitPrice = row.find("td").eq(5).html();
                }
                ServiceAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (ServiceAsset.ExtraMarkup == "" || ServiceAsset.ExtraMarkup == undefined) {
                    ServiceAsset.ExtraMarkup = row.find("td").eq(6).html();
                }

                ServiceAsset.subTotal = row.find("td .subTotal").val();
                if (ServiceAsset.subTotal == "" || ServiceAsset.subTotal == undefined) {
                    ServiceAsset.subTotal = row.find("td").eq(7).html();
                }

                ServiceAsset.TotalPrice = row.find("td .totalPrice").val();
                if (ServiceAsset.TotalPrice == "" || ServiceAsset.TotalPrice == undefined) {
                    ServiceAsset.TotalPrice = row.find("td").eq(9).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                ServiceAsset.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                ServiceAsset.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + ServiceAsset.AssetName + '</td>' +
                '<td class="text-right">' + ServiceAsset.vendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + ServiceAsset.AssetQty + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(ServiceAsset.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblServicesAssetSumary').append(html);

            //totalCostForAssetSummary = totalCostForAssetSummary + parseFloat(ServiceAsset.TotalCost);
            //var taxAmount = 0;
            //if (row.find(".IsTaxApply").is(":checked")) {
            //    totalTaxForAssetSummary = totalTaxForAssetSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //    taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //}
            //totalPriceForAssetSummary = totalPriceForAssetSummary + parseFloat(ServiceAsset.TotalPrice);
            //subTotalForAssetSummary = subTotalForAssetSummary + (parseFloat(ServiceAsset.TotalPrice) - taxAmount);

            totalCostForSummary = totalCostForSummary + parseFloat(ServiceAsset.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(ServiceAsset.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((ServiceAsset.TotalPrice) - taxAmount);
        });

        /////////////////// Material ////////////////////
        $('#tblMaterialsSumary tbody tr').html("");
        $("#tblMaterial tbody tr").each(function () {
            var row = $(this);
            var Material = {};
            var skillsSelect = row.find("td .lstVendor");
            Material.VendorName = skillsSelect.find(':selected').text();
            if (Material.VendorName == "" || Material.VendorName == undefined /*|| Material.VendorName == "-- Select --"*/) {
                Material.VendorName = row.find("td").eq(0).html();
                if (Material.VendorName.length > 1000) {
                    Material.VendorName = "";
                }
            }

            var itemNameSelect = row.find("td .lstItem");
            Material.ItemName = itemNameSelect.find(':selected').text();
            if (Material.ItemName == "" || Material.ItemName == undefined /*|| Material.ItemName == "-- Select --"*/) {
                Material.ItemName = row.find("td").eq(1).html();
                if (Material.ItemName.length > 1000) {
                    Material.ItemName = "";
                }
            }

            var UOMSelect = row.find("td .lstRateType");
            Material.UOMName = UOMSelect.find(':selected').text();
            if (Material.UOMName == "" || Material.UOMName == undefined /*|| Material.UOMName == "-- Select --"*/) {
                Material.UOMName = row.find("td").eq(2).html();
                if (Material.UOMName.length > 1000) {
                    Material.UOMName = "";
                }
            }

            Material.VendorQty = row.find("td .vendorQty").val();
            if (Material.VendorQty == "" || Material.VendorQty == undefined) {
                Material.VendorQty = row.find("td").eq(3).html();
            }
            Material.RawUnitCost = row.find("td .rawUnitCost").val();
            if (Material.RawUnitCost == "" || Material.RawUnitCost == undefined) {
                Material.RawUnitCost = row.find("td").eq(4).html();
            }
            Material.AdditionalCost = row.find("td .additionalCost").val();
            if (Material.AdditionalCost == "" || Material.AdditionalCost == undefined) {
                Material.AdditionalCost = row.find("td").eq(5).html();
            }
            Material.TotalCost = row.find("td .totalCost").val();
            if (Material.TotalCost == "" || Material.TotalCost == undefined) {
                Material.TotalCost = row.find("td").eq(6).html();
            }

            Material.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (Material.IsRateFromMarkup == "False") {

                var custUOMSelect = row.find("td .lstCustRateType ");
                Material.Custuom = custUOMSelect.find(':selected').text();
                if (Material.Custuom == "" || Material.Custuom == undefined /*|| Material.Custuom == "-- Select --"*/) {
                    Material.Custuom = row.find("td").eq(7).html();
                    if (Material.Custuom.length > 1000) {
                        Material.Custuom = "";
                    }
                }
                Material.Qty = row.find("td .qty").val();
                if (Material.Qty == "" || Material.Qty == undefined) {
                    Material.Qty = row.find("td").eq(8).html();
                }
                ratehtml = '<td>' + Material.Custuom + '</td> <td>' + Material.Qty + '</td>';

                Material.UnitPrice = row.find("td .unitPrice").val();
                if (Material.UnitPrice == "" || Material.UnitPrice == undefined) {
                    Material.UnitPrice = row.find("td").eq(9).html();
                }
                Material.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Material.ExtraMarkup == "" || Material.ExtraMarkup == undefined) {
                    Material.ExtraMarkup = row.find("td").eq(10).html();
                }
                Material.subTotal = row.find("td .subTotal").val();
                if (Material.subTotal == "" || Material.subTotal == undefined) {
                    Material.subTotal = row.find("td").eq(11).html();
                }
                Material.TotalPrice = row.find("td .totalPrice").val();
                if (Material.TotalPrice == "" || Material.TotalPrice == undefined) {
                    Material.TotalPrice = row.find("td").eq(13).html();
                }
            } else {
                //Material.Qty = row.find("td .qty").val();
                //if (Material.Qty == "" || Material.Qty == undefined) {
                //    Material.Qty = row.find("td").eq(7).html();
                //}
                Material.UnitPrice = row.find("td .unitPrice").val();
                if (Material.UnitPrice == "" || Material.UnitPrice == undefined) {
                    Material.UnitPrice = row.find("td").eq(7).html();
                }
                Material.ExtraMarkup = row.find("td .extraMarkup").val();
                if (Material.ExtraMarkup == "" || Material.ExtraMarkup == undefined) {
                    Material.ExtraMarkup = row.find("td").eq(8).html();
                }
                Material.subTotal = row.find("td .subTotal").val();
                if (Material.subTotal == "" || Material.subTotal == undefined) {
                    Material.subTotal = row.find("td").eq(9).html();
                }
                Material.TotalPrice = row.find("td .totalPrice").val();
                if (Material.TotalPrice == "" || Material.TotalPrice == undefined) {
                    Material.TotalPrice = row.find("td").eq(11).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                Material.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                Material.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + Material.VendorName + '</td>' +
                '<td>' + Material.ItemName + '</td>' +
                '<td>' + Material.UOMName + '</td>' +
                '<td class="text-right">' + Material.VendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(Material.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + Material.Qty + '</td>' +
                '<td class="text-right">' + parseFloat(Material.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(Material.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblMaterialsSumary').append(html);

            totalCostForSummary = totalCostForSummary + parseFloat(Material.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(Material.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((Material.TotalPrice) - taxAmount);
        });

        $('#tblMaterialsAssetSumary tbody tr').html("");
        $("#tblMaterialAssets tbody tr").each(function () {
            var row = $(this);
            var MaterialAsset = {};
            var skillsSelect = row.find("td .lstAsset");
            MaterialAsset.AssetName = skillsSelect.find(':selected').text();
            if (MaterialAsset.AssetName == "" || MaterialAsset.AssetName == undefined /*|| MaterialAsset.AssetName == "-- Select --"*/) {
                MaterialAsset.AssetName = row.find("td").eq(0).html();
                if (MaterialAsset.AssetName.length > 1000) {
                    MaterialAsset.AssetName = "";
                }
            }

            MaterialAsset.vendorQty = row.find("td .vendorQty").val();
            if (MaterialAsset.vendorQty == "" || MaterialAsset.vendorQty == undefined) {
                MaterialAsset.vendorQty = row.find("td").eq(1).html();
            }

            MaterialAsset.RawUnitCost = row.find("td .rawUnitCost").val();
            if (MaterialAsset.RawUnitCost == "" || MaterialAsset.RawUnitCost == undefined) {
                MaterialAsset.RawUnitCost = row.find("td").eq(2).html();
            }

            MaterialAsset.AdditionalCost = row.find("td .additionalCost").val();
            if (MaterialAsset.AdditionalCost == "" || MaterialAsset.AdditionalCost == undefined) {
                MaterialAsset.AdditionalCost = row.find("td").eq(3).html();
            }

            MaterialAsset.TotalCost = row.find("td .totalCost").val();
            if (MaterialAsset.TotalCost == "" || MaterialAsset.TotalCost == undefined) {
                MaterialAsset.TotalCost = row.find("td").eq(4).html();
            }
            MaterialAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
            var ratehtml = "";
            if (MaterialAsset.IsRateFromMarkup == "False") {
                var custUOMSelect = row.find("td .lstCustRateType ");
                MaterialAsset.Custuom = custUOMSelect.find(':selected').text();
                if (MaterialAsset.Custuom == "" || MaterialAsset.Custuom == undefined /*|| MaterialAsset.Custuom == "-- Select --"*/) {
                    MaterialAsset.Custuom = row.find("td").eq(5).html();
                    if (MaterialAsset.Custuom.length > 1000) {
                        MaterialAsset.Custuom = "";
                    }
                }
                MaterialAsset.AssetQty = row.find("td .qty").val();
                if (MaterialAsset.AssetQty == "" || MaterialAsset.AssetQty == undefined) {
                    MaterialAsset.AssetQty = row.find("td").eq(6).html();
                }
                ratehtml = '<td>' + MaterialAsset.Custuom + '</td> <td>' + MaterialAsset.AssetQty + '</td>';


                MaterialAsset.UnitPrice = row.find("td .unitPrice").val();
                if (MaterialAsset.UnitPrice == "" || MaterialAsset.UnitPrice == undefined) {
                    MaterialAsset.UnitPrice = row.find("td").eq(7).html();
                }
                MaterialAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (MaterialAsset.ExtraMarkup == "" || MaterialAsset.ExtraMarkup == undefined) {
                    MaterialAsset.ExtraMarkup = row.find("td").eq(8).html();
                }

                MaterialAsset.subTotal = row.find("td .subTotal").val();
                if (MaterialAsset.subTotal == "" || MaterialAsset.subTotal == undefined) {
                    MaterialAsset.subTotal = row.find("td").eq(9).html();
                }

                MaterialAsset.TotalPrice = row.find("td .totalPrice").val();
                if (MaterialAsset.TotalPrice == "" || MaterialAsset.TotalPrice == undefined) {
                    MaterialAsset.TotalPrice = row.find("td").eq(11).html();
                }

            } else {
                //MaterialAsset.AssetQty = row.find("td .qty").val();
                //if (MaterialAsset.AssetQty == "" || MaterialAsset.AssetQty == undefined) {
                //    MaterialAsset.AssetQty = row.find("td").eq(5).html();
                //}

                MaterialAsset.UnitPrice = row.find("td .unitPrice").val();
                if (MaterialAsset.UnitPrice == "" || MaterialAsset.UnitPrice == undefined) {
                    MaterialAsset.UnitPrice = row.find("td").eq(5).html();
                }
                MaterialAsset.ExtraMarkup = row.find("td .extraMarkup").val();
                if (MaterialAsset.ExtraMarkup == "" || MaterialAsset.ExtraMarkup == undefined) {
                    MaterialAsset.ExtraMarkup = row.find("td").eq(6).html();
                }

                MaterialAsset.subTotal = row.find("td .subTotal").val();
                if (MaterialAsset.subTotal == "" || MaterialAsset.subTotal == undefined) {
                    MaterialAsset.subTotal = row.find("td").eq(7).html();
                }

                MaterialAsset.TotalPrice = row.find("td .totalPrice").val();
                if (MaterialAsset.TotalPrice == "" || MaterialAsset.TotalPrice == undefined) {
                    MaterialAsset.TotalPrice = row.find("td").eq(9).html();
                }
            }
            var rawtax = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                MaterialAsset.Tax = row.find("td .lblTaxAmount").text().replace('$', '');
                rawtax = row.find("td .lblTaxAmount").text();
            }
            else
                MaterialAsset.Tax = '0';

            var html = '';
            html = '<tr>' +
                '<td>' + MaterialAsset.AssetName + '</td>' +
                '<td class="text-right">' + MaterialAsset.vendorQty + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.RawUnitCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.AdditionalCost).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.TotalCost).toFixed(2) + '</td>' +
                ratehtml +
                //'<td class="text-right">' + MaterialAsset.AssetQty + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.UnitPrice).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.ExtraMarkup).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.subTotal).toFixed(2) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.Tax).toFixed(3) + '</td>' +
                '<td class="text-right">' + parseFloat(MaterialAsset.TotalPrice).toFixed(2) + '</td>' +
                '</tr>';

            $('#tblMaterialsAssetSumary').append(html);

            //totalCostForAssetSummary = totalCostForAssetSummary + parseFloat(MaterialAsset.TotalCost);
            //var taxAmount = 0;
            //if (row.find(".IsTaxApply").is(":checked")) {
            //    totalTaxForAssetSummary = totalTaxForAssetSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //    taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            //}
            //totalPriceForAssetSummary = totalPriceForAssetSummary + parseFloat(MaterialAsset.TotalPrice);
            //subTotalForAssetSummary = subTotalForAssetSummary + (parseFloat(MaterialAsset.TotalPrice) - taxAmount);


            totalCostForSummary = totalCostForSummary + parseFloat(MaterialAsset.TotalCost);
            var taxAmount = 0;
            if (row.find(".IsTaxApply").is(":checked")) {
                totalTaxForSummary = totalTaxForSummary + parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
                taxAmount = parseFloat(row.find("td .lblTaxAmount").text().replace('$', ''));
            }
            totalPriceForSummary = totalPriceForSummary + parseFloat(MaterialAsset.TotalPrice);
            subTotalForSummary = subTotalForSummary + ((MaterialAsset.TotalPrice) - taxAmount);
        });

        $("#lblTaxTotal").text(parseFloat(totalTaxForSummary).toFixed(3));
        $("#lblFstSubTotal").text(parseFloat(totalCostForSummary).toFixed(2));
        $("#lblFstGrandTotal").text(parseFloat(totalCostForSummary).toFixed(2));
        $("#lblSubTotal").text(parseFloat(subTotalForSummary).toFixed(2));
        $("#lblGrandTotal").text(parseFloat(totalPriceForSummary).toFixed(2));
    });

    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })
});



function RemoveRow(that) {
    $(that).closest('tr').remove();
    NetProfit();
};

function NetProfit() {
    var totalCostForSummary = 0;
    var totalPriceForSummary = 0;
    $('#tblEmployeesSumary tbody tr').html("");
    $("#tblEmployee tbody tr").each(function () {
        var row = $(this);
        var Employee = {};
        Employee.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Employee.IsRateFromMarkup == "False") {
            Employee.totalCost = row.find("td .totalCost").val();
            if (Employee.totalCost == "" || Employee.totalCost == undefined) {
                Employee.totalCost = row.find("td").eq(6).html();
            }
            Employee.totalPrice = row.find("td .totalPrice").val();
            if (Employee.totalPrice == "" || Employee.totalPrice == undefined) {
                Employee.totalPrice = row.find("td").eq(11).html();
            }
        } else {
            Employee.totalCost = row.find("td .totalCost").val();
            if (Employee.totalCost == "" || Employee.totalCost == undefined) {
                Employee.totalCost = row.find("td").eq(5).html();
            }
            Employee.totalPrice = row.find("td .totalPrice").val();
            if (Employee.totalPrice == "" || Employee.totalPrice == undefined) {
                Employee.totalPrice = row.find("td").eq(10).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Employee.totalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Employee.totalPrice);
    });

    $('#tblFleetSumary tbody tr').html("");
    $("#tblFleet tbody tr").each(function () {
        var row = $(this);
        var Fleet = {};
        Fleet.TotalCost = row.find("td .totalCost").val();
        if (Fleet.TotalCost == "" || Fleet.TotalCost == undefined) {
            Fleet.TotalCost = row.find("td").eq(6).html();
        }

        Fleet.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Fleet.IsRateFromMarkup == "False") {
            Fleet.TotalPrice = row.find("td .totalPrice").val();
            if (Fleet.TotalPrice == "" || Fleet.TotalPrice == undefined) {
                Fleet.TotalPrice = row.find("td").eq(13).html();
            }
        } else {
            Fleet.TotalPrice = row.find("td .totalPrice").val();
            if (Fleet.TotalPrice == "" || Fleet.TotalPrice == undefined) {
                Fleet.TotalPrice = row.find("td").eq(11).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Fleet.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Fleet.TotalPrice);
    });

    $('#tblFleetAssetSumary tbody tr').html("");
    $("#tblFleetAssets tbody tr").each(function () {
        var row = $(this);
        var FleetAsset = {};
        FleetAsset.TotalCost = row.find("td .totalCost").val();
        if (FleetAsset.TotalCost == "" || FleetAsset.TotalCost == undefined) {
            FleetAsset.TotalCost = row.find("td").eq(4).html();
        }
        FleetAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (FleetAsset.IsRateFromMarkup == "False") {
            FleetAsset.TotalPrice = row.find("td .totalPrice").val();
            if (FleetAsset.TotalPrice == "" || FleetAsset.TotalPrice == undefined) {
                FleetAsset.TotalPrice = row.find("td").eq(11).html();
            }

        } else {
            FleetAsset.TotalPrice = row.find("td .totalPrice").val();
            if (FleetAsset.TotalPrice == "" || FleetAsset.TotalPrice == undefined) {
                FleetAsset.TotalPrice = row.find("td").eq(9).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(FleetAsset.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(FleetAsset.TotalPrice);
    });
    $('#tblEquipmentsSumary tbody tr').html("");
    $("#tblEquipments tbody tr").each(function () {
        var row = $(this);
        var Equipments = {};
        Equipments.TotalCost = row.find("td .totalCost").val();
        if (Equipments.TotalCost == "" || Equipments.TotalCost == undefined) {
            Equipments.TotalCost = row.find("td").eq(6).html();
        }
        Equipments.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Equipments.IsRateFromMarkup == "False") {
            Equipments.TotalPrice = row.find("td .totalPrice").val();
            if (Equipments.TotalPrice == "" || Equipments.TotalPrice == undefined) {
                Equipments.TotalPrice = row.find("td").eq(13).html();
            }
        } else {
            Equipments.TotalPrice = row.find("td .totalPrice").val();
            if (Equipments.TotalPrice == "" || Equipments.TotalPrice == undefined) {
                Equipments.TotalPrice = row.find("td").eq(11).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Equipments.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Equipments.TotalPrice);
    });

    $('#tblEquipmentsAssetSumary tbody tr').html("");
    $("#tblEquipmentAssets tbody tr").each(function () {
        var row = $(this);
        var EquipmentAsset = {};
        EquipmentAsset.TotalCost = row.find("td .totalCost").val();
        if (EquipmentAsset.TotalCost == "" || EquipmentAsset.TotalCost == undefined) {
            EquipmentAsset.TotalCost = row.find("td").eq(4).html();
        }
        EquipmentAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (EquipmentAsset.IsRateFromMarkup == "False") {
            EquipmentAsset.TotalPrice = row.find("td .totalPrice").val();
            if (EquipmentAsset.TotalPrice == "" || EquipmentAsset.TotalPrice == undefined) {
                EquipmentAsset.TotalPrice = row.find("td").eq(11).html();
            }

        } else {
            EquipmentAsset.TotalPrice = row.find("td .totalPrice").val();
            if (EquipmentAsset.TotalPrice == "" || EquipmentAsset.TotalPrice == undefined) {
                EquipmentAsset.TotalPrice = row.find("td").eq(9).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(EquipmentAsset.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(EquipmentAsset.TotalPrice);
    });
    $('#tblHaulSumary tbody tr').html("");
    $("#tblHaul tbody tr").each(function () {
        var row = $(this);
        var Haul = {};

        Haul.TotalCost = row.find("td .totalCost").val();
        if (Haul.TotalCost == "" || Haul.TotalCost == undefined) {
            Haul.TotalCost = row.find("td").eq(6).html();
        }

        Haul.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Haul.IsRateFromMarkup == "False") {
            Haul.TotalPrice = row.find("td .totalPrice").val();
            if (Haul.TotalPrice == "" || Haul.TotalPrice == undefined) {
                Haul.TotalPrice = row.find("td").eq(13).html();
            }
        } else {
            Haul.TotalPrice = row.find("td .totalPrice").val();
            if (Haul.TotalPrice == "" || Haul.TotalPrice == undefined) {
                Haul.TotalPrice = row.find("td").eq(11).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Haul.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Haul.TotalPrice);
    });

    $('#tblHaulAssetSumary tbody tr').html("");
    $("#tblHaulAssets tbody tr").each(function () {
        var row = $(this);
        var HaulAsset = {};
        HaulAsset.TotalCost = row.find("td .totalCost").val();
        if (HaulAsset.TotalCost == "" || HaulAsset.TotalCost == undefined) {
            HaulAsset.TotalCost = row.find("td").eq(4).html();
        }
        HaulAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (HaulAsset.IsRateFromMarkup == "False") {
            HaulAsset.TotalPrice = row.find("td .totalPrice").val();
            if (HaulAsset.TotalPrice == "" || HaulAsset.TotalPrice == undefined) {
                HaulAsset.TotalPrice = row.find("td").eq(11).html();
            }
        } else {
            HaulAsset.TotalPrice = row.find("td .totalPrice").val();
            if (HaulAsset.TotalPrice == "" || HaulAsset.TotalPrice == undefined) {
                HaulAsset.TotalPrice = row.find("td").eq(9).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(HaulAsset.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(HaulAsset.TotalPrice);
    });

    $('#tblServicesSumary tbody tr').html("");
    $("#tblServices tbody tr").each(function () {
        var row = $(this);
        var Service = {};
        Service.TotalCost = row.find("td .totalCost").val();
        if (Service.TotalCost == "" || Service.TotalCost == undefined) {
            Service.TotalCost = row.find("td").eq(6).html();
        }
        Service.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Service.IsRateFromMarkup == "False") {
            Service.TotalPrice = row.find("td .totalPrice").val();
            if (Service.TotalPrice == "" || Service.TotalPrice == undefined) {
                Service.TotalPrice = row.find("td").eq(13).html();
            }
        } else {
            Service.TotalPrice = row.find("td .totalPrice").val();
            if (Service.TotalPrice == "" || Service.TotalPrice == undefined) {
                Service.TotalPrice = row.find("td").eq(11).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Service.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Service.TotalPrice);
    });

    $('#tblServicesAssetSumary tbody tr').html("");
    $("#tblServiceAssets tbody tr").each(function () {
        var row = $(this);
        var ServiceAsset = {};
        ServiceAsset.TotalCost = row.find("td .totalCost").val();
        if (ServiceAsset.TotalCost == "" || ServiceAsset.TotalCost == undefined) {
            ServiceAsset.TotalCost = row.find("td").eq(4).html();
        }
        ServiceAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (ServiceAsset.IsRateFromMarkup == "False") {
            ServiceAsset.TotalPrice = row.find("td .totalPrice").val();
            if (ServiceAsset.TotalPrice == "" || ServiceAsset.TotalPrice == undefined) {
                ServiceAsset.TotalPrice = row.find("td").eq(11).html();
            }

        } else {
            ServiceAsset.TotalPrice = row.find("td .totalPrice").val();
            if (ServiceAsset.TotalPrice == "" || ServiceAsset.TotalPrice == undefined) {
                ServiceAsset.TotalPrice = row.find("td").eq(9).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(ServiceAsset.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(ServiceAsset.TotalPrice);
    });

    $('#tblMaterialsSumary tbody tr').html("");
    $("#tblMaterial tbody tr").each(function () {
        var row = $(this);
        var Material = {};

        Material.TotalCost = row.find("td .totalCost").val();
        if (Material.TotalCost == "" || Material.TotalCost == undefined) {
            Material.TotalCost = row.find("td").eq(6).html();
        }
        Material.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        if (Material.IsRateFromMarkup == "False") {
            Material.TotalPrice = row.find("td .totalPrice").val();
            if (Material.TotalPrice == "" || Material.TotalPrice == undefined) {
                Material.TotalPrice = row.find("td").eq(13).html();
            }
        } else {
            Material.TotalPrice = row.find("td .totalPrice").val();
            if (Material.TotalPrice == "" || Material.TotalPrice == undefined) {
                Material.TotalPrice = row.find("td").eq(11).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(Material.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(Material.TotalPrice);
    });

    $('#tblMaterialsAssetSumary tbody tr').html("");
    $("#tblMaterialAssets tbody tr").each(function () {
        var row = $(this);
        var MaterialAsset = {};
        MaterialAsset.TotalCost = row.find("td .totalCost").val();
        if (MaterialAsset.TotalCost == "" || MaterialAsset.TotalCost == undefined) {
            MaterialAsset.TotalCost = row.find("td").eq(4).html();
        }
        MaterialAsset.IsRateFromMarkup = row.find(".isRateFromMarkup").val();
        var ratehtml = "";
        if (MaterialAsset.IsRateFromMarkup == "False") {
            MaterialAsset.TotalPrice = row.find("td .totalPrice").val();
            if (MaterialAsset.TotalPrice == "" || MaterialAsset.TotalPrice == undefined) {
                MaterialAsset.TotalPrice = row.find("td").eq(11).html();
            }
        } else {
            MaterialAsset.TotalPrice = row.find("td .totalPrice").val();
            if (MaterialAsset.TotalPrice == "" || MaterialAsset.TotalPrice == undefined) {
                MaterialAsset.TotalPrice = row.find("td").eq(9).html();
            }
        }
        totalCostForSummary = totalCostForSummary + parseFloat(MaterialAsset.TotalCost);
        totalPriceForSummary = totalPriceForSummary + parseFloat(MaterialAsset.TotalPrice);
    });
    var margin = ((totalPriceForSummary - totalCostForSummary) / totalPriceForSummary) * 100;
    if (isNaN(margin) || !isFinite(margin)) {
        margin = 0;
    }
    $('.netProfitMargin').text(margin.toFixed(2));
    $('.NetProfitMargin').val(margin.toFixed(2));
    var markup = ((totalPriceForSummary - totalCostForSummary) / totalCostForSummary) * 100;
    if (isNaN(markup) || !isFinite(margin)) {
        markup = 0;
    }
    $('.netProfitMarkup').text(markup.toFixed(2));
    $('.NetProfitMarkup').val(markup.toFixed(2));
}

function GetCustomerUOMForEmployee(that) {
    var changeOrderId = $("#ChangeOrderId").val();
    var customerId = $('.CustomerId').val();
    var itemCodeId = $(that).closest("tr").find(".employeeTitle").val();
    if (customerId == '' || customerId == undefined || itemCodeId == '' || itemCodeId == undefined) {
        $(that).closest("tr").find(".rateType").empty();
        $(that).closest("tr").find(".rateType").append("<option value>-- Select --</option>");
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: customerId, itemCodeId: itemCodeId, changeOrderId: changeOrderId },
        url: '/ChangeOrderRequest/GetCustomerUOMForEmployee',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".rateType").empty();
                $(that).closest("tr").find(".rateType").append("<option value>-- Select --</option>");
                if (res.Data.length > 0) {
                    for (var i = 0; i < res.Data.length; i++) {
                        $(that).closest("tr").find(".rateType").append("<option value='" + res.Data[i].Value + "'>" + res.Data[i].Text + "</option>");
                    }
                }
            }
            else {
            }
        },
        error: function (e) {
        }
    });
}

function GetEmployeeRate(that) {

    var EmpId = $(that).closest("tr").find(".lstEmployee").val();
    var changeOrderId = $("#ChangeOrderId").val();
    var itemCodeId = $(that).closest("tr").find(".employeeTitle").val();

    var RateTypeId = $(that).closest("tr").find(".rateType").val();
    if ($('.isRateFromMarkupProject').val() == 'False') {
        if (RateTypeId == null || RateTypeId == undefined || RateTypeId == "") {
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find('.extraMarkup').val(0.00);
            $(that).closest("tr").find(".subTotal").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
            $(that).closest("tr").find(".lblTaxAmount").text(0.000);
            $(that).closest("tr").find(".TaxAmount").val(0.000);
            $(that).closest("tr").find(".IsTaxApply").prop('checked', false);
            TotalPriceCalculationForEmployee(that);
            return;
        }
    }

    var extraMarkup = $(that).closest("tr").find(".extraMarkup").val();
    if (EmpId == null || EmpId == undefined || EmpId == "") {
        $(that).closest("tr").find('.employeeTitle').val('');
        $(that).closest("tr").find(".rawUnitCost").val(0.00);
        $(that).closest("tr").find(".unitPrice").val(0.00);
        TotalPriceCalculationForEmployee(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,//new change 
        data: { changeOrderId: changeOrderId, employeeId: EmpId, itemCodeId: itemCodeId, rateId: RateTypeId, extraMarkup: extraMarkup },
        url: '/ChangeOrderRequest/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.data.PayRollRate).toFixed(2));
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);

                TotalCostCalculationForEmployee(that);
            }
            else {
                $(that).closest("tr").find('.employeeTitle').val('');
                $(that).closest("tr").find(".rawUnitCost").val(0.00);
                $(that).closest("tr").find(".unitPrice").val(0.00);
                TotalCostCalculationForEmployee(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find('.employeeTitle').val('');
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            TotalCostCalculationForEmployee(that);
        }
    });
}

function GetCustomerUOM(that) {
    var customerId = $('.CustomerId').val();
    var itemCodeId = $(that).closest("tr").find(".lstItem").val();
    if (customerId == '' || customerId == undefined || itemCodeId == '' || itemCodeId == undefined) {
        $(that).closest("tr").find(".lstCustRateType").empty();
        $(that).closest("tr").find(".lstCustRateType").append("<option value>-- Select --</option>");
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: customerId, itemCodeId: itemCodeId },
        url: '/ChangeOrderRequest/GetCustomerUOM',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".lstCustRateType").empty();
                $(that).closest("tr").find(".lstCustRateType").append("<option value>-- Select --</option>");
                if (res.Data.length > 0) {
                    for (var i = 0; i < res.Data.length; i++) {
                        $(that).closest("tr").find(".lstCustRateType").append("<option value='" + res.Data[i].Value + "'>" + res.Data[i].Text + "</option>");
                    }
                }
            }
            else {
            }
        },
        error: function (e) {
        }
    });
}

function TotalPriceCalculationForEmployee(that) {
    var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);
    var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val() ?? 0);
    var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup ").val() ?? 0);
    var extraMarkupamt = (unitPrice * extraMarkup) / 100;
    var subTotal = qty * (unitPrice + extraMarkupamt);
    $(that).closest("tr").find(".subTotal").val(subTotal.toFixed(2));

    if ($('#TaxApplicable').val() == 'Yes') {
        //var tax = $('#TaxPercentage').val();
        var tax = parseFloat($('#TaxPercentage').val() ?? 0);
        var taxamount = qty * ((unitPrice * tax) / 100);
        $(that).closest("tr").find(".lblTaxAmount").text(parseFloat(taxamount).toFixed(3));
        $(that).closest("tr").find(".TaxAmount").val(parseFloat(taxamount).toFixed(3));

        if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
            var totalPrice = (qty * (unitPrice + extraMarkupamt)) + taxamount;
            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
        }
        else {
            var totalPrice = qty * (unitPrice + extraMarkupamt);
            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
        }
    } else {
        var total = qty * (unitPrice + extraMarkupamt)
        $(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
    }
    NetProfit();
    //$(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
}

function TotalCostCalculationForEmployee(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 Decimlas places
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('tr').find('.UOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.qty').val());
        $(that).closest('tr').find('.qty').val(fqty);
    }

    var qty = parseFloat($(that).closest("tr").find(".qty ").val() ?? 0);
    var rawUnitCost = parseFloat($(that).closest("tr").find(".rawUnitCost").val() ?? 0);
    var additionalCost = parseFloat($(that).closest("tr").find(".additionalCost").val() ?? 0);

    var totalCost = qty * (rawUnitCost + additionalCost);
    $(that).closest("tr").find(".totalCost").val(totalCost.toFixed(2));

    TotalPriceCalculationForEmployee(that);
}

/*Fiil Item Based On Vendor And Category*/
function FillItemDdl(that, CategortText) {

    var _url = '/Project/FillVendorUOMddl';
    var VendorId = $(that).closest("tr").find(".lstVendor").val();

    if (VendorId == undefined || VendorId == '') {
        $(that).closest("tr").find(".lstItem").empty();
        $(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
        $(that).closest("tr").find(".lstRateType").empty();
        $(that).closest("tr").find(".lstRateType").append("<option value=''>--Select--</option>");

        $(that).closest("tr").find(".lstItem").val('');
        $(that).closest("tr").find(".rawUnitCost").val(0.00);
        $(that).closest("tr").find(".totalCost").val(0.00);
        $(that).closest("tr").find(".lstCustRateType").val('');
        $(that).closest("tr").find(".unitPrice").val(0.00);
        $(that).closest("tr").find(".lblTaxAmount").text(0);
        $(that).closest("tr").find(".qty").val(0.00);
        $(that).closest("tr").find(".TaxAmount").val(0.000);
        $(that).closest("tr").find(".extraMarkup").val(0.00);
        $(that).closest("tr").find(".totalPrice").val(0.00);
        $(that).closest("tr").find(".subTotal").val(0.00);
        $(that).closest("tr").find(".IsTaxApply").prop('checked', false);
        return;
    }
    $.ajax({
        url: _url,
        type: "Get",
        //data: { vendorId: VendorId, jobTicketCateogy: CategortText, projectId: ProjectId},
        data: { vendorId: VendorId, jobTicketCateogy: CategortText },
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(that).closest("tr").find(".lstItem").empty();
                $(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
                if (response.Data.ListOfItem.length > 0) {
                    for (var i = 0; i < response.Data.ListOfItem.length; i++) {
                        $(that).closest("tr").find(".lstItem").append("<option value='" + response.Data.ListOfItem[i].Value + "'>" + response.Data.ListOfItem[i].Text + "</option>");
                    }
                }
                $(that).closest("tr").find(".lstRateType").empty();
                $(that).closest("tr").find(".lstRateType").append("<option value=''>--Select--</option>");
                if (response.Data.ListOfVendorUOM.length > 0) {
                    for (var i = 0; i < response.Data.ListOfVendorUOM.length; i++) {
                        $(that).closest("tr").find(".lstRateType").append("<option value='" + response.Data.ListOfVendorUOM[i].Value + "'>" + response.Data.ListOfVendorUOM[i].Text + "</option>");
                    }
                }
            }
            else {
                $(that).closest("tr").find(".lstItem").empty();
                $(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
                $(that).closest("tr").find(".lstRateType").empty();
                $(that).closest("tr").find(".lstRateType").append("<option value=''>--Select--</option>");
            }
        },
        error: function () {
            $(that).closest("tr").find(".lstItem").empty();
            $(that).closest("tr").find(".lstRateType").empty();
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".qty").val(0.00);
            $(that).closest("tr").find(".extraMarkup").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
        }
    });
}

function GetRawUnitCost(that) {
    var RateTypeId = $(that).closest("tr").find(".lstRateType").val();
    var VendorId = $(that).closest("tr").find(".lstVendor").val();
    var itemId = $(that).closest("tr").find(".lstItem").val();
    if (itemId != '' || itemId != undefined) {
        GetCustomerUOM(that);
    }
    if (RateTypeId == null || RateTypeId == undefined || RateTypeId == "" || VendorId == null || VendorId == undefined || VendorId == "" || itemId == null || itemId == undefined || itemId == "") {

        $(that).closest("tr").find(".lstRateType").val('');
        $(that).closest("tr").find(".lstCustRateType").val('');
        $(that).closest("tr").find(".rawUnitCost").val(0.00);
        $(that).closest("tr").find(".unitPrice").val(0.00);
        $(that).closest("tr").find(".vendorQty").val(0.00);
        $(that).closest("tr").find(".qty").val(0.00);
        $(that).closest("tr").find(".extraMarkup").val(0.00);
        $(that).closest("tr").find(".totalPrice").val(0.00);
        $(that).closest("tr").find(".IsTaxApply").prop('checked', false);

        TotalCostCalculation(that);
        GetUnitPriceForItem(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { vendorId: VendorId, itemCodeId: itemId, vendorUOMId: RateTypeId },
        url: '/ChangeOrderRequest/GetRawUnitCost',
        success: function (res) {
            if (res != null && res != undefined) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.Data.UnitPrice).toFixed(2));
                $(that).closest("tr").find(".VendorUOMType").val(res.Data.UOMType);

                TotalCostCalculation(that);
                GetUnitPriceForItem(that);
            }
            else {
                $(that).closest("tr").find(".rawUnitCost").val(0.00);
                $(that).closest("tr").find(".unitPrice").val(0.00);
                $(that).closest("tr").find(".vendorQty").val(0.00);
                $(that).closest("tr").find(".extraMarkup").val(0.00);
                $(that).closest("tr").find(".totalPrice").val(0.00);

                TotalCostCalculation(that);
                GetUnitPriceForItem(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".vendorQty").val(0.00);
            $(that).closest("tr").find(".extraMarkup").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);

            TotalCostCalculation(that);
            GetUnitPriceForItem(that);
        }
    });



}

/////Get And Set Fleet,Equipment,Hauler,Servide and Material Rate
function GetUnitPriceForItem(that) {
    var changeOrderId = $("#ChangeOrderId").val();
    var VendorUOMID = $(that).closest("tr").find(".lstRateType").val();
    var VendorId = $(that).closest("tr").find(".lstVendor").val();
    var itemId = $(that).closest("tr").find(".lstItem").val();
    var extraMarkup = $(that).closest("tr").find(".extraMarkup").val();
    var CustomerUOMID = $(that).closest("tr").find(".lstCustRateType").val();

    if ($('.isRateFromMarkupProject').val() == 'False') {
        if (CustomerUOMID == '' || CustomerUOMID == undefined) {
            $(that).closest("tr").find(".qty").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".extraMarkup").val(0.00);
            $(that).closest("tr").find(".subTotal").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
            $(that).closest("tr").find(".lblTaxAmount").text(0.000);
            $(that).closest("tr").find(".TaxAmount").val(0.000);
            $(that).closest("tr").find(".IsTaxApply").prop('checked', false);
            return;
        }
    }

    if (changeOrderId == null || changeOrderId == undefined || changeOrderId == "" ||
        /*VendorUOMID == null || VendorUOMID == undefined || VendorUOMID == "" ||*/
        VendorId == null || VendorId == undefined || VendorId == "" ||
        itemId == null || itemId == undefined || itemId == "") {
        $(that).closest("tr").find(".unitPrice").val(0.00);
        TotalPriceCalculation(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { changeOrderId: changeOrderId, vendorId: VendorId, itemId: itemId, vendorUOMId: VendorUOMID, customerUOMId: CustomerUOMID, extraMarkup: extraMarkup },
        url: '/ChangeOrderRequest/GetItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.UnitPrice).toFixed(2));
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
                TotalPriceCalculation(that);
            }
            else {
                $(that).closest("tr").find(".unitPrice").val(0.00);
                TotalPriceCalculation(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".unitPrice").val(0.00);
            TotalPriceCalculation(that);
        }
    });

}

/* Asset Raw Unit Cost Get*/
function GetAssetRawUnitCost(that, tableId) {
    var assignAssetId = $(that).closest("tr").find(".lstAsset").val();
    var customerId = $('.CustomerId').val();
    //var selectdAst = 0;
    //if (assignAssetId != "" && assignAssetId != undefined && assignAssetId != "00000000-0000-0000-0000-000000000000") {
    //    selectdAst = $('#' + tableId + ' .assignAssetId').filter(function () { return this.value == assignAssetId }).length;
    //    if (selectdAst > 0) {
    //        toastr.info("Please select different Asset.", "Validation");
    //        $(that).closest("tr").find(".lstAsset").val($(".lstAsset option:first").val());
    //        return;
    //    }
    //}
    //$(that).closest("tr").find('.assignAssetId').val(assignAssetId);

    if (assignAssetId == null || assignAssetId == undefined || assignAssetId == "") {
        $(that).closest("tr").find(".vendorQty").val(0.00);
        $(that).closest("tr").find(".rawUnitCost").val(0.00);
        $(that).closest("tr").find(".additionalCost").val(0.00);
        $(that).closest("tr").find(".totalCost").val(0.00);
        $(that).closest("tr").find(".totalCost").val(0.00);
        $(that).closest("tr").find(".lstCustRateType").val('');
        $(that).closest("tr").find(".qty").val(0.00);
        $(that).closest("tr").find(".unitPrice").val(0.00);
        $(that).closest("tr").find(".extraMarkup").val(0.00);
        $(that).closest("tr").find(".subTotal").val(0.00);
        $(that).closest("tr").find(".totalPrice").val(0.00);
        $(that).closest("tr").find(".lblTaxAmount").text(0);
        $(that).closest("tr").find(".TaxAmount").val(0.000);
        $(that).closest("tr").find(".IsTaxApply").prop('checked', false);
        $(that).closest("tr").find(".lstCustRateType").empty();
        $(that).closest("tr").find(".lstCustRateType").append("<option value>-- Select --</option>");

        TotalCostCalculation(that);
        GetUnitPriceForAsset(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { assignAssetId: assignAssetId, customerId: customerId },
        url: '/ChangeOrderRequest/GetRawUnitCostForAsset',
        success: function (res) {
            if (res != null && res != undefined) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.Data.RawUnitCost).toFixed(2));
                $(that).closest("tr").find(".lstCustRateType").empty();
                $(that).closest("tr").find(".lstCustRateType").append("<option value>-- Select --</option>");
                if (res.Data.ListOfCustomerUOM.length > 0) {
                    for (var i = 0; i < res.Data.ListOfCustomerUOM.length; i++) {
                        $(that).closest("tr").find(".lstCustRateType").append("<option value='" + res.Data.ListOfCustomerUOM[i].Value + "'>" + res.Data.ListOfCustomerUOM[i].Text + "</option>");
                    }
                }
                TotalCostCalculation(that);
                GetUnitPriceForAsset(that);
            }
            else {
                $(that).closest("tr").find(".rawUnitCost").val(0.00);
                TotalCostCalculation(that);
                GetUnitPriceForAsset(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            TotalCostCalculation(that);
            GetUnitPriceForAsset(that);
        }
    });
}

function GetUnitPriceForAsset(that) {
    var changeOrderId = $("#ChangeOrderId").val();
    var assignAssetId = $(that).closest("tr").find(".lstAsset").val();
    var extraMarkup = $(that).closest("tr").find(".extraMarkup").val();
    var CustomerUOMID = $(that).closest("tr").find(".lstCustRateType").val();

    if ($('.isRateFromMarkupProject').val() == 'False') {
        if (CustomerUOMID == '' || CustomerUOMID == undefined) {
            $(that).closest("tr").find(".qty").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".extraMarkup").val(0.00);
            $(that).closest("tr").find(".subTotal").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
            $(that).closest("tr").find(".lblTaxAmount").text(0.000);
            $(that).closest("tr").find(".TaxAmount").val(0.000);
            $(that).closest("tr").find(".IsTaxApply").prop('checked', false);
            return;
        }
    }

    if (changeOrderId == null || changeOrderId == undefined || changeOrderId == "" ||
        assignAssetId == null || assignAssetId == undefined || assignAssetId == "") {
        $(that).closest("tr").find(".unitPrice").val(0.00);
        TotalPriceCalculation(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { changeOrderId: changeOrderId, assignAssetId: assignAssetId, customerUOMId: CustomerUOMID, extraMarkup: extraMarkup },
        url: '/ChangeOrderRequest/GetUnitPriceForAsset',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.UnitPrice).toFixed(2));
                $(that).closest("tr").find(".AssetUOMType").val(res.data.UOMType);
                TotalPriceCalculation(that);
            }
            else {
                $(that).closest("tr").find(".unitPrice").val(0.00);
                $(that).closest("tr").find(".AssetUOMType").val('');
                TotalPriceCalculation(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".unitPrice").val(0.00);
            TotalPriceCalculation(that);
        }
    });

}


function TotalCostCalculation(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 Decimlas places
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check Customer UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('tr').find('.UOMType').length > 0 && $(that).closest('tr').find('.UOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.qty').val());
        $(that).closest('tr').find('.qty').val(fqty);
    }
    // Check Vendor UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    else if ($(that).closest('tr').find('.VendorUOMType').length > 0 && $(that).closest('tr').find('.VendorUOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.vendorQty').val());
        $(that).closest('tr').find('.vendorQty').val(fqty);
    }
    // Check Asset UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    else if ($(that).closest('tr').find('.AssetUOMType').length > 0 && $(that).closest('tr').find('.AssetUOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.qty').val());
        $(that).closest('tr').find('.qty').val(fqty);
    }

    var vendorQty = parseFloat($(that).closest("tr").find(".vendorQty").val() ?? 0.00);
    var rawUnitCost = parseFloat($(that).closest("tr").find(".rawUnitCost").val() ?? 0.00);
    var additionalCost = parseFloat($(that).closest("tr").find(".additionalCost").val() ?? 0.00);

    var totalCost = vendorQty * (rawUnitCost + additionalCost);
    $(that).closest("tr").find(".totalCost").val(totalCost.toFixed(2));

    TotalPriceCalculation(that);
}

function TotalPriceCalculation(that, isPlaces = false) {
    //Set 2 Decimlas places
    if (isPlaces == true) {
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    var isRateFromMarkupProject = $('.isRateFromMarkupProject').val();
    if (isRateFromMarkupProject == "False") {
        var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0.00);
        var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val() ?? 0.00);
        var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup ").val() ?? 0.00);
        var extraMarkupamt = (unitPrice * extraMarkup) / 100;
        var subTotal = qty * (unitPrice + extraMarkupamt);
        $(that).closest("tr").find(".subTotal").val(subTotal.toFixed(2));

        if ($('#TaxApplicable').val() == 'Yes') {
            //var tax = $('#TaxPercentage').val();
            var tax = parseFloat($('#TaxPercentage').val() ?? 0.00);
            var taxamount = qty * ((unitPrice * tax) / 100);
            $(that).closest("tr").find(".lblTaxAmount").text(parseFloat(taxamount).toFixed(3));
            $(that).closest("tr").find(".TaxAmount").val(parseFloat(taxamount).toFixed(3));

            if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
                var totalPrice = (qty * (unitPrice + extraMarkupamt)) + taxamount;
                $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
            }
            else {
                var totalPrice = qty * (unitPrice + extraMarkupamt);
                $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
            }
        } else {
            var total = qty * (unitPrice + extraMarkupamt)
            $(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
        }
    }
    else {
        var qty = parseFloat($(that).closest("tr").find(".vendorQty").val() ?? 0.00);
        var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val() ?? 0.00);
        var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup ").val() ?? 0.00);
        var extraMarkupamt = (unitPrice * extraMarkup) / 100;
        var subTotal = qty * (unitPrice + extraMarkupamt);
        $(that).closest("tr").find(".subTotal").val(subTotal.toFixed(2));

        if ($('#TaxApplicable').val() == 'Yes') {
            //var tax = $('#TaxPercentage').val();
            var tax = parseFloat($('#TaxPercentage').val() ?? 0.00);
            var taxamount = qty * ((unitPrice * tax) / 100);
            $(that).closest("tr").find(".lblTaxAmount").text(parseFloat(taxamount).toFixed(3));
            $(that).closest("tr").find(".TaxAmount").val(parseFloat(taxamount).toFixed(3));

            if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
                var totalPrice = (qty * (unitPrice + extraMarkupamt)) + taxamount;
                $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
            }
            else {
                var totalPrice = qty * (unitPrice + extraMarkupamt);
                $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
            }
        } else {
            var total = qty * (unitPrice + extraMarkupamt)
            $(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
        }
    }
    NetProfit();
    //$(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
}

function ChangeOrderBidJobValidation() {
    jQuery.validator.addClassRules('templateName', {
        required: true
    });
    jQuery.validator.addClassRules('qty', {
        required: true
    });
    jQuery.validator.addClassRules('lstVendor', {
        required: true
    });
    jQuery.validator.addClassRules('lstItem', {
        required: true
    });
    jQuery.validator.addClassRules('lstRateType', {
        required: true
    });
    jQuery.validator.addClassRules('vendorQty', {
        required: true,
        /*min: 1*/
    });
    jQuery.validator.addClassRules('lstAsset', {
        required: true
    });
    jQuery.validator.addClassRules('vendorQty', {
        required: true
    });
    jQuery.validator.addClassRules('lstEmployee', {
        required: true
    });
    jQuery.validator.addClassRules('employeeTitle', {
        required: true
    });
    $("#formChangeOrderBidJob").validate({
        ignore: "",
        rules: {
            BidClassId: { required: true },
            BidItemId: { required: true },
            BidItemQty: { required: true, min: 1 }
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
        },
        invalidHandler: function (event, validator) {
            if (validator.errorList.length) {
                $('ul.resp-tabs-list > li[aria-controls=' + $(validator.errorList[0].element).closest(".p-3").attr("aria-labelledby") + ']').click()
            }
        },
    });


}


function EditEmployee(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblEmployee >tbody >tr').length == 0)
                $('#tblEmployee').append(result);
            else if (index == 0)
                $('#tblEmployee > tbody > tr').eq(index).before(result);
            else
                $('#tblEmployee > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditFleet(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditFleet';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblFleet >tbody >tr').length == 0)
                $('#tblFleet').append(result);
            else if (index == 0)
                $('#tblFleet > tbody > tr').eq(index).before(result);
            else
                $('#tblFleet > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditEquipments(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditEquipment';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblEquipments >tbody >tr').length == 0)
                $('#tblEquipments').append(result);
            else if (index == 0)
                $('#tblEquipments > tbody > tr').eq(index).before(result);
            else
                $('#tblEquipments > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditHaul(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditHaul';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblHaul >tbody >tr').length == 0)
                $('#tblHaul').append(result);
            else if (index == 0)
                $('#tblHaul > tbody > tr').eq(index).before(result);
            else
                $('#tblHaul > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditService(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditService';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblServices >tbody >tr').length == 0)
                $('#tblServices').append(result);
            else if (index == 0)
                $('#tblServices > tbody > tr').eq(index).before(result);
            else
                $('#tblServices > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditMaterial(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditMaterial';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblMaterial >tbody >tr').length == 0)
                $('#tblMaterial').append(result);
            else if (index == 0)
                $('#tblMaterial > tbody > tr').eq(index).before(result);
            else
                $('#tblMaterial > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditEquipmentAssets(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditEquipmentAsset';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, tabType: "Equipment", templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblEquipmentAssets >tbody >tr').length == 0)
                $('#tblEquipmentAssets').append(result);
            else if (index == 0)
                $('#tblEquipmentAssets > tbody > tr').eq(index).before(result);
            else
                $('#tblEquipmentAssets > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditFleetAssets(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditFleetAsset';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, tabType: "Fleet", templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblFleetAssets >tbody >tr').length == 0)
                $('#tblFleetAssets').append(result);
            else if (index == 0)
                $('#tblFleetAssets > tbody > tr').eq(index).before(result);
            else
                $('#tblFleetAssets > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditHaulAssets(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditHaulAsset';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, tabType: "Haul", templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblHaulAssets >tbody >tr').length == 0)
                $('#tblHaulAssets').append(result);
            else if (index == 0)
                $('#tblHaulAssets > tbody > tr').eq(index).before(result);
            else
                $('#tblHaulAssets > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditServiceAssets(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditServiceAsset';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, tabType: "Service", templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblServiceAssets >tbody >tr').length == 0)
                $('#tblServiceAssets').append(result);
            else if (index == 0)
                $('#tblServiceAssets > tbody > tr').eq(index).before(result);
            else
                $('#tblServiceAssets > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditMaterialAssets(that) {
    var templatechangeOrderId = $("#TemplateChangeOrderId").val();
    var changeOrderId = $("#TemplateChangeOrderId").val();
    if (changeOrderId != undefined || changeOrderId != "00000000-0000-0000-0000-000000000000")
        changeOrderId = $("#ChangeOrderId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/ChangeOrderRequest/AddEditMaterialAsset';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, changeOrderId: changeOrderId, tabType: "Material", templatechangeOrderId: templatechangeOrderId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblMaterialAssets >tbody >tr').length == 0)
                $('#tblMaterialAssets').append(result);
            else if (index == 0)
                $('#tblMaterialAssets > tbody > tr').eq(index).before(result);
            else
                $('#tblMaterialAssets > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function taxCheck(that) {
    // IsTax Apply Calculation
    if ($('#TaxApplicable').val() == 'Yes') {
        var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);
        if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
            //var tax = parseFloat($(that).closest("tr").find(".lblTaxAmount").text());
            var tax = parseFloat($(that).closest("tr").find(".TaxAmount").val());
            var TotalPrice = parseFloat($(that).closest("tr").find(".totalPrice").val() ?? 0);
            var total = tax + TotalPrice;
            $(that).closest('tr').find(".totalPrice").val(total.toFixed(2));
        } else {
            //var tax = parseFloat($(that).closest("tr").find(".lblTaxAmount").text());
            var tax = parseFloat($(that).closest("tr").find(".TaxAmount").val());
            var TotalPrice = parseFloat($(that).closest("tr").find(".totalPrice").val() ?? 0);
            var total = TotalPrice - tax;
            $(that).closest('tr').find(".totalPrice").val(total.toFixed(2));
        }
    }
    NetProfit();
}
function EditEmployyeUser(id) {
    window.open("/User/Edit?Id=" + id + "&location=employeeuser", "_blank");
}
function EditManageVendor(id) {
    window.open("/ManageVendor/Edit?Id=" + id + "&isListlocation=No", "_blank");
}
function EditManageAsset(id) {
    window.open("/ManageAsset/Edit?assetId=" + id, "_blank");
}

