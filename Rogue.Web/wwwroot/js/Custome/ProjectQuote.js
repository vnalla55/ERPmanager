$(document).ready(function () {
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
                }
                else {
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $("#SupervisorId").select2();
    $(".page2").hide();
    $(".page3").hide();
    $(".page4").hide();



    $(document).on("submit", "#formProject", function (e) {
        ProjectValidation();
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
                    //toastr.success(res.Message, "Success");
                    //setTimeout(function () {
                    window.location.href = "/Project/AddProjectBidJobs?projectId=" + res.Data;
                    //}, 3000)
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

    $(document).on("submit", "#formQuotePdf", function (e) {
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
                    window.location.href = "/Project/Index";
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

    $(document).on("submit", "#formProjectJobItem", function (e) {
        ProjectJobItemValidation();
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
                    window.location.href = "/Project/AddProjectBidJobs?projectId=" + res.Data + "&location=" + redirectLocation;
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

    $('input[type=radio][name=IsMarkupRate]').change(function () {
        if ($('input[name=IsMarkupRate]:checked').val() == "True") {
            $(".markup").hide();
            $(".pricesheet").show();
        }
        else {
            $(".markup").show();
            $(".pricesheet").hide();
        }
    });
    $('input[type=radio][name=IsMarkupRate]').trigger("change");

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

    $(document).on("click", "#btnAddNewJobItem", function (e) {
        e.preventDefault();
        var ProjectId = $("#hdnProjectId").val();
        var redirectLocation = $('#RedirectLocation').val();
        var Url = "/Project/AddProjectJobItem?projectId=" + ProjectId + "&location=" + redirectLocation;
        window.location.href = Url;
    });

    $(document).on("change", "#CustomerId", function (e) {
        var CusId = $(this).val();
        if (CusId != undefined && CusId == "-1") {
            $("#CustSideModal").modal('show');
            var vendorId = $("#Id").val();
            var _url = '/Project/AddCustomer';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorId },
                success: function (result) {
                    $("#CustSideModal").modal('show');
                    $("#CustSideModal .modal-title").html("Add Customer");
                    $("#dvcusthtml").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        else {
            $('#CustomerIdValue').val(CusId);
            var Lease = $("#LeaseLocationId").val();
            var CusRep = $("#CustomerRepresentativeId").val() != '' || $("#CustomerRepresentativeId").val() == null ? '' : $("#CustomerRepresentativeId").val().toUpperCase();
            if (CusId == undefined || CusId == "" || CusId == null) {
                //toastr.info("Please Select Customer", "Validation");
                return;
            }
            var _url = '/Project/GetCustomerDetails?customerId=' + CusId;
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#Email").val(response.Data.Email);
                        $("#Phone").val(response.Data.Phone);
                        $("#StreetAddress").val(response.Data.Address);
                        //$("#CityName").val(response.Data.City);
                        ////$("#StateName").val(response.Data.State);
                        //$("#StateName").val(response.Data.StateId);
                        $("#formProject #StateId").val(response.Data.StateId);
                        // $("#CountyId").val(response.Data.CountyId);
                        // $("#CityId").val(response.Data.CityId);

                        $("#ZipCode").val(response.Data.ZipCode);
                        $("#CustomerName").val(response.Data.CustomerName);
                        $("#FaxNo").val(response.Data.FaxNumber);

                        if (response.Data.ListOfCounty != undefined) {
                            $("#CountyId").empty();
                            $("#CountyId").append("<option value>-- Select --</option>");
                            if (response.Data.ListOfCounty.length > 0) {
                                for (var i = 0; i < response.Data.ListOfCounty.length; i++) {
                                    $("#CountyId").append("<option value='" + response.Data.ListOfCounty[i].Value + "'>" + response.Data.ListOfCounty[i].Text + "</option>");
                                }
                            }
                            $("#CountyId").val(response.Data.CountyId);
                        }
                        if (response.Data.ListOfCity != undefined) {
                            $("#CityId").empty();
                            $("#CityId").append("<option value>-- Select --</option>");
                            if (response.Data.ListOfCity.length > 0) {
                                for (var i = 0; i < response.Data.ListOfCity.length; i++) {
                                    $("#CityId").append("<option value='" + response.Data.ListOfCity[i].Value + "'>" + response.Data.ListOfCity[i].Text + "</option>");
                                }
                            }
                            $("#CityId").val(response.Data.CityId);
                        }

                        if (response.Data.ListOfLeaseLocation != undefined) {
                            $("#LeaseLocationId").empty();
                            $("#LeaseLocationId").append("<option value>-- Select --</option>");
                            if (response.Data.ListOfLeaseLocation.length > 0) {
                                for (var i = 0; i < response.Data.ListOfLeaseLocation.length; i++) {
                                    $("#LeaseLocationId").append("<option value='" + response.Data.ListOfLeaseLocation[i].Value + "'>" + response.Data.ListOfLeaseLocation[i].Text + "</option>");
                                }
                            }
                            $("#LeaseLocationId").val(Lease);
                        }

                        if (response.Data.ListOfCustomerForeman != undefined) {
                            $("#CustomerRepresentativeId").empty();
                            $("#CustomerRepresentativeId").append("<option value='-1'>+ Add New Customer Representative </option>");
                            if (response.Data.ListOfCustomerForeman.length > 0) {
                                for (var i = 0; i < response.Data.ListOfCustomerForeman.length; i++) {
                                    $("#CustomerRepresentativeId").append("<option value='" + response.Data.ListOfCustomerForeman[i].Value + "'>" + response.Data.ListOfCustomerForeman[i].Text + "</option>");
                                }
                            }
                            $("#CustomerRepresentativeId").val(CusRep);
                        }

                    }
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
            GetCustomerData();
        }
    });

    $(document).on("change", "#CustomerRepresentativeId", function (e) {
        var CusId = $(this).val();
        if (CusId == undefined || CusId == "" || CusId == null) {
            //toastr.info("Please Select Customer", "Validation");
            return;
        }
        if (CusId != undefined && CusId == "-1") {
            $("#CustRepSideModal").modal('show');
            var customerId = $("#CustomerId").val();
            var _url = '/Project/AddCustomerRepresentative';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { customerId: customerId },
                success: function (result) {
                    $("#CustRepSideModal").modal('show');
                    $("#CustRepSideModal .modal-title").html("Add Customer Representative");
                    $("#dvcusRepthtml").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        else {
            var _url = '/Project/GetCustomerFormanDetails?customerId=' + CusId;
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#ContactPersonFaxNumber").val(response.Data.FaxNumber);
                        $("#ContactPersonPhoneNumer").val(response.Data.Phone);
                        $("#ContactPersonEmail").val(response.Data.Email);
                    }
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
        }
    });

    //$("#CustomerId").trigger("change");
    //$("#CustomerSalesTaxTypeId").trigger("change");
    if ($("#CustomerRepresentativeId").val() != '-1') {
        $("#CustomerRepresentativeId").trigger("change");
    }

    $(document).on("click", "#btnViewRate", function (e) {
        e.preventDefault();
        var CusId = $("#CustomerId").val();
        if (CusId == undefined || CusId == "" || CusId == null) {
            toastr.info("Please Select Customer", "Validation");
            return;
        }
        var URL = "/Customer/CustomerPriceSheet?customerId=" + CusId
        window.open(URL, '_blank');
    });

    $(document).on("click", "#CustRepSideModal .close, #CustRepSideModal #btnCancel", function (e) {
        if ($('#CustomerRepValue').val() == '') {
            $('#CustomerRepresentativeId').val('');
        }
        else {
            $('#CustomerRepresentativeId').val($('#CustomerRepValue').val());
        }
    });


    $(document).on("change", "#EmployeeTitleId", function (e) {
        var EnpTtlId = $("#EmployeeTitleId").val();
        if (EnpTtlId == undefined || EnpTtlId == "" || EnpTtlId == null) {
            toastr.info("Please select at least one employee title", "Validation");
            return;
        }
        var ids = [];
        $(".employeeList .Employee").each(function (a, b) {
            var id = $(b).attr("id");
            if (jQuery.inArray(id.toUpperCase(), EnpTtlId) === -1) {
                $(b).remove();
            }
        })

        //const diff = (a, b) => b.filter((i) => a.indexOf(i) === -1);
        //var difrent = diff(ids, EnpTtlId);

        EnpTtlId.filter(function (elem) {
            if ($("." + elem.toLowerCase()) == undefined || $("." + elem.toLowerCase()).length == 0) {
                ids.push(elem);
            }
        });



        //$.map(difrent, function (elem) {

        //    ids.push(elem)
        //})

        //var idArr = [];
        //EnpTtlId.each(function (index,id) {
        //    idArr.push(id);
        //});


        var rowCount = $(".RowCount").length;
        var titltName = $("#EmployeeTitleId").find(':selected').text();
        var _url = '/Project/EmployeeTitleToName';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { employeeTitleId: ids },
            success: function (result) {
                /*if (response.Code == 200 && response.Data != undefined) {*/
                //var html = "";
                //html = "<div class='col-sm-4 col-md-4 col-lg-4'><div class='row'><div class='col-sm-12 col-md-12 col-lg-12'><B>" + titltName + "</B></div></div>";
                //for (var i = 0; i < response.Data.length; i++) {
                //    rowCount += i;
                //    html += "<div class='form-check RowCount'><input type='hidden' value=" + response.Data[i].EmployeeId + " name='ProjectEmployeeMappingViewModels[" + rowCount + "].EmployeeId' id='ProjectEmployeeMappingViewModels_" + rowCount + "__EmployeeId'/><input class='form-check-input' type='checkbox' value='true' name='ProjectEmployeeMappingViewModels[" + rowCount + "].IsUsed' id='ProjectEmployeeMappingViewModels_" + rowCount + "__IsUsed'><label class='form-check-label' for='ProjectEmployeeMappingViewModels_" + rowCount + "__IsUsed'>" + response.Data[i].EmployeeName + "</label></div >";
                //}
                //html += "</div>";
                //$(".employeeList").append(html);
                $(".employeeList").append(result);
                /*}*/
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

        //var ddlEmpTitle = document.getElementById('EmployeeTitleId');
        //ddlEmpTitle.remove(ddlEmpTitle.selectedIndex);

        $("#exampleModalCenter").modal('hide');
    });

    $(document).on("click", "#btnProInfoNext", function (e) {
        //$(".page1").hide();
        //$(".page2").show();
        //$("#step1").removeClass("active");
        //$("#step2").addClass("active");
        $(".page2").show();
        $(".page1").hide();
        $(".page3").hide();
        $(".page4").hide();
        $("#step2").addClass("active");
        if ($("#step1").hasClass("active"))
            $("#step1").removeClass("active");
        if ($("#step3").hasClass("active"))
            $("#step3").removeClass("active");
        if ($("#step4").hasClass("active"))
            $("#step4").removeClass("active");
    });

    $(document).on("click", "#btnCntBack", function (e) {
        $(".page1").show();
        $(".page2").hide();
        $(".page3").hide();
        $(".page4").hide();
        $("#step1").addClass("active");
        if ($("#step2").hasClass("active"))
            $("#step2").removeClass("active");
        if ($("#step3").hasClass("active"))
            $("#step3").removeClass("active");
        if ($("#step4").hasClass("active"))
            $("#step4").removeClass("active");

    });

    $(document).on("click", "#btnCntNext", function (e) {
        //$(".page3").show();
        //$(".page2").hide();
        //$("#step2").removeClass("active");
        //$("#step3").addClass("active");

        $(".page3").show();
        $(".page1").hide();
        $(".page2").hide();
        $(".page4").hide();
        $("#step3").addClass("active");
        if ($("#step1").hasClass("active"))
            $("#step1").removeClass("active");
        if ($("#step2").hasClass("active"))
            $("#step2").removeClass("active");
        if ($("#step4").hasClass("active"))
            $("#step4").removeClass("active");
    });

    $(document).on("click", "#btnPMSBack", function (e) {
        //$(".page2").show();
        //$(".page3").hide();
        //$("#step3").removeClass("active");
        //$("#step2").addClass("active");
        $(".page2").show();
        $(".page1").hide();
        $(".page3").hide();
        $(".page4").hide();
        $("#step2").addClass("active");
        if ($("#step3").hasClass("active"))
            $("#step3").removeClass("active");
        if ($("#step1").hasClass("active"))
            $("#step1").removeClass("active");
        if ($("#step4").hasClass("active"))
            $("#step4").removeClass("active");
    });

    $(document).on("click", "#btnPMSNext", function (e) {
        //$(".page4").show();
        //$(".page3").hide();
        //$("#step3").removeClass("active");
        //$("#step4").addClass("active");

        $(".page4").show();
        $(".page1").hide();
        $(".page2").hide();
        $(".page3").hide();
        $("#step4").addClass("active");
        if ($("#step1").hasClass("active"))
            $("#step1").removeClass("active");
        if ($("#step2").hasClass("active"))
            $("#step2").removeClass("active");
        if ($("#step3").hasClass("active"))
            $("#step3").removeClass("active");
    });

    $(document).on("click", "#btnUCBack", function (e) {
        //$(".page3").show();
        //$(".page4").hide();
        //$("#step4").removeClass("active");
        //$("#step3").addClass("active");

        $(".page3").show();
        $(".page1").hide();
        $(".page2").hide();
        $(".page4").hide();
        $("#step3").addClass("active");
        if ($("#step1").hasClass("active"))
            $("#step1").removeClass("active");
        if ($("#step2").hasClass("active"))
            $("#step2").removeClass("active");
        if ($("#step4").hasClass("active"))
            $("#step4").removeClass("active");
    });

    $(document).on("click", "#step1", function (e) {
        $("#btnCntBack").trigger("click");
    });

    $(document).on("click", "#step2", function (e) {
        $("#btnProInfoNext").trigger("click");
    });

    $(document).on("click", "#step3", function (e) {
        $("#btnCntNext").trigger("click");
    });

    $(document).on("click", "#step4", function (e) {
        $("#btnPMSNext").trigger("click");
    });

    $(document).on("change", "#rngPM", function (e) {
        $("#ProfitMarginPercentage").val($(this).val());
    });

    $(document).on("change", "#rngTRP", function (e) {
        $("#TaxRatePercentage").val(parseFloat($(this).val()).toFixed(3));
    });

    $(document).on("change", "#rngOHRP", function (e) {
        $("#OverHeadRatePercentage").val($(this).val());
    });

    $(document).on("change", "#rngBRP", function (e) {
        $("#BondRatePercentage").val($(this).val());
    });

    $(document).on("change", "#ProfitMarginPercentage", function (e) {
        $("#rngPM").val($(this).val());
        $(".profitMargine").text("Profit Margin    " + parseFloat($(this).val()).toFixed(2) + "%");
    });

    $(document).on("change", "#TaxRatePercentage", function (e) {
        $("#rngTRP").val($(this).val());
        $(".taxRate").text("Tax Rate                " + parseFloat($(this).val()).toFixed(2) + "%");
    });

    $(document).on("change", "#OverHeadRatePercentage", function (e) {
        $("#rngOHRP").val($(this).val());
        $(".overheadRate").text("Overhead Rate  " + parseFloat($(this).val()).toFixed(2) + "%");
    });

    $(document).on("change", "#BondRatePercentage", function (e) {
        $("#rngBRP").val($(this).val());
    });
    $("#ProfitMarginPercentage").trigger("change");
    $("#TaxRatePercentage").trigger("change");
    $("#OverHeadRatePercentage").trigger("change");
    $("#BondRatePercentage").trigger("change");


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

        //var totaltaxforalltab = totalTaxForSummary + totalTaxForAssetSummary;
        //$("#lblTaxTotal").text(totaltaxforalltab.toFixed(2));
        //var totalsubtotalforalltab = totalCostForSummary + totalCostForAssetSummary;
        //$("#lblFstSubTotal").text(totalsubtotalforalltab.toFixed(2));
        //$("#lblFstGrandTotal").text(totalsubtotalforalltab.toFixed(2));
        //var subtotalforalltab = subTotalForSummary + subTotalForAssetSummary;
        //$("#lblSubTotal").text(subtotalforalltab.toFixed(2));
        //var totalpriceforalltab = totalPriceForSummary + totalPriceForAssetSummary;
        //$("#lblGrandTotal").text(totalpriceforalltab.toFixed(2));


        //$("#lblFstAssetSubTotal").text(totalCostForAssetSummary.toFixed(2));
        //$("#lblFstAssetGrandTotal").text(totalCostForAssetSummary.toFixed(2));
        //$("#lblAssetTaxTotal").text(totalTaxForAssetSummary.toFixed(2));
        //$("#lblAssetGrandTotal").text(totalPriceForAssetSummary.toFixed(2));
        //$("#lblAssetSubTotal").text(subTotalForAssetSummary.toFixed(2));
    });

    //////////////////////////////////////  Start Customer  ////////////////////////////////////////////

    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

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

    var newCustOptions = [];

    $(document).on("submit", "#formAddCust", function (e) {
        PCustomerValidation();
        var lastValPc = $("#CustSideModal #CustomerName").val();
        if (parseInt($("#Id").val()) == 0 && newCustOptions.includes(lastValPc)) {
            toastr.info("Customer already exist!", "Validation");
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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#CustSideModal #CustomerName").val() + " </option>";
                    $("#CustSideModal #CustomerName").val('');
                    $("#CustSideModal").modal('hide');
                    $("#CustomerId").append(optionAddhtml);
                    if (parseInt($("#Id").val()) > 0)
                        $("#CustomerId").val(res.Data);
                    else {
                        var lastVal = $('#CustomerId option:last').text().trim();
                        newCustOptions.push(lastVal);
                        $("#CustomerId option:contains(" + lastVal + ")").attr('selected', 'selected');

                        $("#CustomerId").trigger("change");
                    }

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

    $(document).on("submit", "#formAddCustomRepresentative", function (e) {
        JobCommissionerValidation();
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
                    var firstName = $("#CustRepSideModal #FirstName").val();
                    var lastName = $("#CustRepSideModal #LastName").val();
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + firstName + " " + lastName + " </option>";
                    $("#CustRepSideModal #CustomerName").val('');
                    $("#CustRepSideModal").modal('hide');
                    $("#CustomerRepresentativeId").append(optionAddhtml);
                    //$("#CustomerRepresentativeId").val(res.Data);
                    //$("#CustomerRepresentativeId").trigger("change");
                    if (parseInt($("#Id").val()) > 0)
                        $("#CustomerRepresentativeId").val(res.Data);
                    else {
                        var lastVal = $('#CustomerRepresentativeId option:last').text().trim();
                        newCustOptions.push(lastVal);
                        $("#CustomerRepresentativeId option:contains(" + lastVal + ")").attr('selected', 'selected');

                        $("#CustomerRepresentativeId").trigger("change");
                    }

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
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columnameProjectQuote", function (e) {
        var grid = $("#ProjectGrid").data("kendoGrid");
        var ColumnName = $("#columnameProjectQuote").val();
        if (findValueInArray("Project Quote Name", ColumnName)) {
            grid.showColumn("ProjectOrQuoteName");
        }
        else {
            grid.hideColumn("ProjectOrQuoteName");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Total Cost ($)", ColumnName)) {
            grid.showColumn("TotalCost");
        }
        else {
            grid.hideColumn("TotalCost");
        }
        if (findValueInArray("Total Quote ($)", ColumnName)) {
            grid.showColumn("TotalQuote");
        }
        else {
            grid.hideColumn("TotalQuote");
        }
        if (findValueInArray("Created Date", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Project Type", ColumnName)) {
            grid.showColumn("ProjectType");
        }
        else {
            grid.hideColumn("ProjectType");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Contact name", ColumnName)) {
            grid.showColumn("ContactPersonName");
        }
        else {
            grid.hideColumn("ContactPersonName");
        }
        if (findValueInArray("Customer Received Date", ColumnName)) {
            grid.showColumn("CustomerReceivedDate");
        }
        else {
            grid.hideColumn("CustomerReceivedDate");
        }
        if (findValueInArray("Customer Approval", ColumnName)) {
            grid.showColumn("CustomerApprovedStatus");
        }
        else {
            grid.hideColumn("CustomerApprovedStatus");
        }
    });
    gridLoadHideColumnProjectQuote();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#ProjectGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

});

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#ProjectGrid").data("kendoGrid");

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
                $("#modal-common-project").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(2);
                $("#IsCustomer").val(false);
                $("#modal-common-project .modal-title").text("Invoice Type");
                //$.ajax({
                //    type: "POST",
                //    url: '/Project/ProjectApproveReject',
                //    data: { PQidS: idSArr, status: status },
                //    dataType: "json",
                //    success: function (res) {
                //        if (res.Code == 200) {
                //            CommonGridRefresh();
                //            toastr.success(res.Message, "Success");

                //        } else if (res.Code == 300) {
                //            CommonGridRefresh();
                //            toastr.info(res.Message, "Info");

                //        } else if (res.Code == 424) {
                //            CommonGridRefresh();
                //            toastr.error(res.Message, "Error");
                //        }
                //        else {
                //            toastr.error(res.Msg, "Error");
                //        }
                //        $('.checkAllJTList').prop('checked', false);

                //    },
                //    error: function () {
                //        /*toastr.error("Error while inserting data", "Error");*/
                //    }
                //});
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
        toastr.info("Please select at least one Project Quotes.", "Validation");
    }
}

function gridLoadHideColumnProjectQuote() {
    var _url = '/Project/GetGridColumnDynamicProjectQuote';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ProjectGrid").data("kendoGrid");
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

                var grid = $("#ProjectGrid").data("kendoGrid");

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

function gridSaveColumnProjectQuote() {

    var grid = $("#ProjectGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'ProjectId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'ProjectId') {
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
        var _url = '/Project/SaveGridColumnDynamicProjectQuote';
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
$("#columnameProjectQuote").selectpicker({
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


function PCustomerValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');
    $("#formAddCust").validate({
        rules: {
            CustomerName: { required: true, maxlength: 200 },
            Email: { email: true, maxlength: 100 },
            Address: { maxlength: 250 },
            PhoneNo: { maxlength: 10, regex: "^[0-9]{10}$" },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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


function JobCommissionerValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formAddCustomRepresentative").validate({
        rules: {
            CustomerId: { required: true },
            FirstName: { required: true, maxlength: 100 },
            LastName: { required: true, maxlength: 100 },
            Email: { required: true, email: true, maxlength: 100 },
            Address: { maxlength: 250 },
            //ZipCode: { maxlength: 20 },
            //Phone: { maxlength: 20 },
            Phone: { maxlength: 10, regex: "^[0-9]{10}$" },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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

$(document).on("change", ".CStateId", function (e) {
    var _url = '/Customer/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".CCountyId").empty();
                $(".CCountyId").append("<option value>-- Select --</option>");
                $(".CCityId").empty();
                $(".CCityId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $(".CCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            } else {
                $(".CCountyId").empty();
                $(".CCountyId").append("<option value>-- Select --</option>");
                $(".CCity").empty();
                $(".CCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".CCountyId", function (e) {
    var _url = '/Customer/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".CCity").empty();
                $(".CCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $(".CCity").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            } else {
                $(".CCity").empty();
                $(".CCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});


$(document).on("change", ".CrStateId", function (e) {
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".CrCountyId").empty();
                $(".CrCountyId").append("<option value>-- Select --</option>");
                $(".CrCity").empty();
                $(".CrCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $(".CrCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                $(".CrCounty").empty();
                $(".CrCounty").append("<option value>-- Select --</option>");
                $(".CrCity").empty();
                $(".CrCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".CrCountyId", function (e) {
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $(".CrCity").empty();
                $(".CrCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $(".CrCity").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                $(".CrCity").empty();
                $(".CrCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

//////////////////////////////////////  END Customer  ////////////////////////////////////////////
NetProfit();

var EmployeeRate;
var ContractEmployeeRate;
var EquipmentRate;
var HaulRate;
var ServiceRate;
var MaterialRate;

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblEmployee').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditEmployee(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

function GetEmployeeRate(that) {

    var EmpId = $(that).closest("tr").find(".lstEmployee").val();
    var ProjectId = $("#ProjectId").val();
    var itemCodeId = $(that).closest("tr").find(".employeeTitle").val();
    var RateTypeId = $(that).closest("tr").find(".rateType").val();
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
        data: { projectId: ProjectId, employeeId: EmpId, itemCodeId: itemCodeId, rateId: RateTypeId, extraMarkup: extraMarkup },
        url: '/Project/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.data.PayRollRate).toFixed(2));
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.Rate).toFixed(2));
                var isPerDiemSetting = $(that).closest('tr').find(".employeeTitle option:selected").attr("data-IsPerDiemSetting");
                if (isPerDiemSetting != "True") {
                    GetCustomerUOMForEmployee(that);
                }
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


function GetEmployeeRates(that) {

    var EmpId = $(that).closest("tr").find(".lstEmployee").val();
    var ProjectId = $("#ProjectId").val();
    var itemCodeId = $(that).closest("tr").find(".employeeTitle").val();

    var RateTypeId = $(that).closest("tr").find(".rateType").val();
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
        data: { projectId: ProjectId, employeeId: EmpId, itemCodeId: itemCodeId, rateId: RateTypeId, extraMarkup: extraMarkup },
        url: '/Project/GetEmployeeRates',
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


function showHideRowProjectHistory(row) {
    if ($("#" + row).is(':visible')) {
        $("#" + row).toggle();
    } else {
        var _url = '/Project/ViewHistoryDetail';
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

//function SetEmployeeRate(that) {

//    var ProjectId = $("#ProjectId").val();
//    var DetailTableId = $(that).closest("tr").find(".id").val();
//    var EmpId = $(that).closest("tr").find(".lstEmployee").val();
//    var RateTypeId = $(that).val();
//    if (EmpId == null || EmpId == undefined || EmpId == "") {
//        return;
//    }
//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: false,
//        data: { projectId: ProjectId, employeeId: EmpId, rateId: RateTypeId },
//        url: '/Project/GetEmployeeRates',
//        success: function (res) {
//            if (res != null && res != undefined && res.Code == 200) {
//                $(that).closest("tr").find(".rawUnitCost").val(res.data.PayRollRate);
//                $(that).closest("tr").find(".unitPrice").val(res.data.Rate);
//                Calculation(that);
//            }
//            else {
//                toastr.info(res.Message, "Validation")
//            }
//        },
//        error: function (e) {
//        }
//    });

//    //if (EmployeeRate.data.EmployeeId != $(that).closest("tr").find(".lstEmployee").val().toLowerCase()) {
//    //    GetEmployeeRate(that);
//    //}

//    //var rateTypeId = $(that).val();
//    //if (EmployeeRate != null) {
//    //    switch (rateTypeId) {
//    //        case "1":
//    //            $(that).closest('tr').find('.unitPrice').val(EmployeeRate.data.Rate);
//    //            break;
//    //        case "2":
//    //            $(that).closest('tr').find('.unitPrice').val(EmployeeRate.data.OverTimeRate);
//    //            break;
//    //        case "3":
//    //            $(that).closest('tr').find('.unitPrice').val(0);
//    //            break;
//    //        default:
//    //            $(that).closest('tr').find('.unitPrice').val(0);
//    //    }
//    //    Calculation(that);
//    //}
//}

/*Contract Employee Details*/
$(document).on("click", "#btnAddContractEmployee", function (e) {
    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditContractEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblContractEmployee').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditContractEmployee(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId = undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditContractEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblContractEmployee >tbody >tr').length == 0)
                $('#tblContractEmployee').append(result);
            else if (index == 0)
                $('#tblContractEmployee > tbody > tr').eq(index).before(result);
            else
                $('#tblContractEmployee > tbody > tr').eq(index - 1).after(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

function GetContractEmployeeRate(that) {
    var EmpId = $(that).closest("tr").find(".lstEmployee").val();

    //var selectdEMP = 0;
    //if (EmpId != "" && EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
    //    selectdEMP = $('#tblContractEmployee .contractEmployeeId').filter(function () { return this.value == EmpId }).length;
    //    if (selectdEMP > 0) {
    //        toastr.info("Please select different Contract Employee.", "Validation");
    //        $(that).closest("tr").find(".lstEmployee").val($(".lstEmployee option:first").val());
    //        return;
    //    }
    //}
    //$(that).closest("tr").find('.contractEmployeeId').val(EmpId);


    var ProjectId = $("#ProjectId").val();
    var DetailTableId = $(that).closest("tr").find(".id").val();

    //var EmpId = $(that).val();
    var RateTypeId = $(that).closest("tr").find(".rateType").val();
    var extraMarkup = $(that).closest("tr").find(".extraMarkup").val();
    if (EmpId == null || EmpId == undefined || EmpId == "") {
        $(that).closest("tr").find(".rawUnitCost").val(0.00);
        $(that).closest("tr").find(".unitPrice").val(0.00);
        TotalPriceCalculation(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: false,
        data: { projectId: ProjectId, employeeId: EmpId, rateId: RateTypeId, extraMarkup: extraMarkup },
        url: '/Project/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.data.PayRollRate).toFixed(2));
                $(that).closest("tr").find(".employeeTitle").val(res.data.EmployeTitleId.toUpperCase());
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.Rate).toFixed(2));
                TotalPriceCalculation(that);
            }
            else {
                $(that).closest("tr").find(".rawUnitCost").val(0.00);
                $(that).closest("tr").find(".unitPrice").val(0.00);
                TotalPriceCalculation(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            TotalPriceCalculation(that);
        }
    });
}

//function SetContractEmployeeRate(that) {
//    var ProjectId = $("#ProjectId").val();
//    var RateTypeId = $(that).val();
//    var DetailTableId = $(that).closest("tr").find(".id").val();
//    var EmpId = $(that).closest("tr").find(".lstEmployee").val();
//    if (EmpId == null || EmpId == undefined || EmpId == "") {
//        return;
//    }
//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: true,
//        data: { projectId: ProjectId, employeeId: EmpId, rateId: RateTypeId },
//        url: '/Project/GetContractEmployeeRates',
//        success: function (res) {
//            if (res != null && res != undefined && res.Code == 200) {
//                $(that).closest("tr").find(".rawUnitCost").val(res.data.PayRollRate);
//                $(that).closest("tr").find(".unitPrice").val(res.data.Rate);
//                Calculation(that);
//            }
//            else {
//                toastr.info(res.Message, "Validation")
//            }
//        },
//        error: function (e) {
//        }
//    });
//    //if (ContractEmployeeRate.data.EmployeeId != $(that).closest("tr").find(".lstEmployee").val().toLowerCase()) {
//    //    GetEmployeeRate(that);
//    //}

//    //var rateTypeId = $(that).val();
//    //if (ContractEmployeeRate != null) {
//    //    switch (rateTypeId) {
//    //        case "1":
//    //            $(that).closest('tr').find('.unitPrice').val(ContractEmployeeRate.data.Rate);
//    //            break;
//    //        case "2":
//    //            $(that).closest('tr').find('.unitPrice').val(ContractEmployeeRate.data.OverTimeRate);
//    //            break;
//    //        case "3":
//    //            $(that).closest('tr').find('.unitPrice').val(0);
//    //            break;
//    //        default:
//    //            $(that).closest('tr').find('.unitPrice').val(0);
//    //    }
//    //    Calculation(that);
//    //}
//}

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditFleet';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblFleet').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditFleet(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditFleet';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditEquipment';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblEquipments').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditEquipments(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditEquipment';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditHaul';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblHaul').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditHaul(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditHaul';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditService';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblServices').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditService(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditService';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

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

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditMaterial';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId },
        success: function (result) {
            $('#tblMaterial').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditMaterial(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditMaterial';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, templateProjectId: templateProjectId },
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
};

/*Fiil Item Based On Vendor And Category*/
function FillItemDdl(that, CategortText) {

    var _url = '/Project/FillVendorUOMddl';
    var VendorId = $(that).closest("tr").find(".lstVendor").val();

    if (VendorId == undefined || VendorId == '') {
        //$(that).closest("tr").find(".lstItem").empty();
        //$(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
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
        data: { vendorId: VendorId },
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                //$(that).closest("tr").find(".lstItem").empty();
                //$(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
                //if (response.Data.ListOfItem.length > 0) {
                //    for (var i = 0; i < response.Data.ListOfItem.length; i++) {
                //        $(that).closest("tr").find(".lstItem").append("<option value='" + response.Data.ListOfItem[i].Value + "'>" + response.Data.ListOfItem[i].Text + "</option>");
                //    }
                //}
                $(that).closest("tr").find(".lstRateType").empty();
                $(that).closest("tr").find(".lstRateType").append("<option value=''>--Select--</option>");
                if (response.Data.ListOfVendorUOM.length > 0) {
                    for (var i = 0; i < response.Data.ListOfVendorUOM.length; i++) {
                        $(that).closest("tr").find(".lstRateType").append("<option value='" + response.Data.ListOfVendorUOM[i].Value + "'>" + response.Data.ListOfVendorUOM[i].Text + "</option>");
                    }
                }
            }
            else {
                //$(that).closest("tr").find(".lstItem").empty();
                //$(that).closest("tr").find(".lstItem").append("<option value=''>--Select--</option>");
                $(that).closest("tr").find(".lstRateType").empty();
                $(that).closest("tr").find(".lstRateType").append("<option value=''>--Select--</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
            //$(that).closest("tr").find(".lstItem").empty();
            $(that).closest("tr").find(".lstRateType").empty();
            $(that).closest("tr").find(".rawUnitCost").val(0.00);
            $(that).closest("tr").find(".unitPrice").val(0.00);
            $(that).closest("tr").find(".qty").val(0.00);
            $(that).closest("tr").find(".extraMarkup").val(0.00);
            $(that).closest("tr").find(".totalPrice").val(0.00);
        }
    });
}


function GetAssetRate(that) {
    var ProjectId = $("#ProjectId").val();
    var AssignAssetId = $(that).closest("tr").find(".listFleet").val();
    var RateTypeId = $(that).closest("tr").find(".lstRateType").val();
    var VendorId = $(that).closest("tr").find(".lstVendor").val();
    if (AssignAssetId == null || AssignAssetId == undefined || AssignAssetId == "") {
        return;
    }
    if (RateTypeId == null || RateTypeId == undefined || RateTypeId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { projectId: ProjectId, assignAssetId: AssignAssetId, rateTypeId: RateTypeId, vendorId: VendorId },
        url: '/Project/GetRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("tr").find(".rawUnitCost").val(parseFloat(res.data.RawUnitCost).toFixed(2));
                $(that).closest("tr").find(".unitPrice").val(parseFloat(res.data.UnitPrice).toFixed(2));
            }
            else {
                $(that).closest("tr").find(".rawUnitCost").val(0.00);
                $(that).closest("tr").find(".unitPrice").val(0.00);
            }
        },
        error: function (e) {
        }
    });
}

/*Get And Set Fleet,Equipment,Hauler,Servide and Material Rate*/
//function GetAndSetRate(that) {
//    var ProjectId = $("#ProjectId").val();
//    var AssignAssetId = $(that).closest("tr").find(".listFleet").val();
//    var RateTypeId = $(that).closest("tr").find(".lstRateType").val();
//    var VendorId = $(that).closest("tr").find(".lstVendor").val();
//    var itemId = $(that).closest("tr").find(".lstItem").val();
//    //if (AssignAssetId == null || AssignAssetId == undefined || AssignAssetId == "") {
//    //    return;
//    //}
//    if (RateTypeId == null || RateTypeId == undefined || RateTypeId == "") {
//        return;
//    }
//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: true,
//        data: { projectId: ProjectId, assignAssetId: AssignAssetId, rateTypeId: RateTypeId, vendorId: VendorId, itemId: itemId},
//        url: '/Project/GetItemCodeRates',
//        success: function (res) {
//            if (res != null && res != undefined && res.Code == 200) {
//                $(that).closest("tr").find(".rawUnitCost").val(res.data.RawUnitCost);
//                $(that).closest("tr").find(".unitPrice").val(res.data.UnitPrice);
//            }
//            else {
//                $(that).closest("tr").find(".rawUnitCost").val(0);
//                $(that).closest("tr").find(".unitPrice").val(0);
//            }
//        },
//        error: function (e) {
//        }
//    });
//}

/////Get And Set Fleet,Equipment,Hauler,Servide and Material Rate
function GetUnitPriceForItem(that) {
    var ProjectId = $("#ProjectId").val();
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

    if (ProjectId == null || ProjectId == undefined || ProjectId == "" ||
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
        data: { projectId: ProjectId, vendorId: VendorId, itemId: itemId, vendorUOMId: VendorUOMID, customerUOMId: CustomerUOMID, extraMarkup: extraMarkup },
        url: '/Project/GetItemCodeRates',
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



///////================================WORKING CODE============================

//function TotalPriceCalculation(that) {
//    var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);
//    var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val() ?? 0);
//    var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup ").val() ?? 0);
//    var extraMarkupamt = (unitPrice * extraMarkup) / 100;

//    if ($('#TaxApplicable').val() == 'Yes') {
//        var tax = parseFloat($('#TaxPercentage').val() ?? 0);
//        var taxamount = (unitPrice * tax) / 100;
//        $(that).closest("tr").find(".lblTaxAmount").text(taxamount.toFixed(2));
//        $(that).closest("tr").find(".TaxAmount").val(taxamount.toFixed(2));

//        if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
//            var totalPrice = qty * (unitPrice + taxamount + extraMarkupamt);
//            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
//        }
//        else {
//            var totalPrice = qty * (unitPrice + extraMarkupamt);
//            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
//        }
//    } else {
//        var total = qty * (unitPrice + extraMarkupamt)
//        $(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
//    }
//}


//////////========================NEW CODE==========================

//function TotalPriceCalculation(that) {
//    var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);
//    var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val() ?? 0);
//    var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup ").val() ?? 0);
//    var extraMarkupamt = (unitPrice * extraMarkup) / 100;
//    var subTotal = qty * (unitPrice + extraMarkupamt);
//    $(that).closest("tr").find(".subTotal").val(subTotal.toFixed(2));

//    if ($('#TaxApplicable').val() == 'Yes') {
//        //var tax = $('#TaxPercentage').val();
//        var tax = parseFloat($('#TaxPercentage').val() ?? 0);
//        var taxamount = qty * ((unitPrice * tax) / 100);
//        $(that).closest("tr").find(".lblTaxAmount").text(taxamount.toFixed(2));
//        $(that).closest("tr").find(".TaxAmount").val(taxamount.toFixed(2));

//        if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
//            var totalPrice = (qty * (unitPrice + extraMarkupamt)) + taxamount;
//            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
//        }
//        else {
//            var totalPrice = qty * (unitPrice + extraMarkupamt);
//            $(that).closest("tr").find(".totalPrice").val(totalPrice.toFixed(2));
//        }
//    } else {
//        var total = qty * (unitPrice + extraMarkupamt)
//        $(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
//    }

//    //$(that).closest("tr").find(".totalPrice").val(total.toFixed(2));
//}


//////================================Changes Code=====================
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


//////==============================WORKING CODE===============================

//function taxCheck(that) {
//    // IsTax Apply Calculation
//    if ($('#TaxApplicable').val() == 'Yes') {
//        var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);
//        if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
//            //var tax = parseFloat($(that).closest("tr").find(".lblTaxAmount").text());
//            var tax = parseFloat($(that).closest("tr").find(".TaxAmount").val());
//            var TotalPrice = parseFloat($(that).closest("tr").find(".totalPrice").val() ?? 0);
//            var total = (qty * tax) + TotalPrice;
//            $(that).closest('tr').find(".totalPrice").val(total.toFixed(2));
//        } else {
//            //var tax = parseFloat($(that).closest("tr").find(".lblTaxAmount").text());
//            var tax = parseFloat($(that).closest("tr").find(".TaxAmount").val());
//            var TotalPrice = parseFloat($(that).closest("tr").find(".totalPrice").val() ?? 0);
//            var total = TotalPrice - (qty * tax);
//            $(that).closest('tr').find(".totalPrice").val(total.toFixed(2));
//        }
//    }
//}


//////////========================NEW CODE==========================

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

function AddExtraMarkupInUnitPrice(that) {
    var unitPrice = parseFloat($(that).closest("tr").find(".unitPrice").val());
    var extraMarkup = parseFloat($(that).closest("tr").find(".extraMarkup").val());
    var qty = parseFloat($(that).closest("tr").find(".qty").val() ?? 0);

    var extraMarkupValue = (unitPrice * extraMarkup) / 100;
    $(that).closest("tr").find(".unitPrice").val(extraMarkupValue + unitPrice);
    TotalPriceCalculation(that);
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
        url: '/Project/GetRawUnitCost',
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


function EditBidJob(that) {
    //hdnProId
    var ProjectTempId = $("#hdnTemplateProjectId").val();
    var ProjectId = $("#hdnProjectId").val();
    /*var ProjectId = $("#hdnProjectId").val();*/
    var BidClassId = $(that).closest("tr").find(".hdnBidClassId").val();
    var BidItemId = $(that).closest("tr").find(".hdnBidItemId").val();
    var redirectLocation = $('#RedirectLocation').val();
    var _url = "/Project/EditProjectJobItems?projectId=" + ProjectId + "&proTempId=" + ProjectTempId + "&bidClassId=" + BidClassId + "&bidItemId=" + BidItemId + "&location=" + redirectLocation;
    window.location.href = _url;
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    data: { projectId: ProjectId, bidClassId: BidClassId, bidItemId: BidItemId },
    //    success: function (result) {
    //    },
    //    error: function (jqXHR) {
    //    },
    //    complete: function (jqXHR, status) {
    //    }
    //});
}

function DeleteBidJobRow(that) {
    var ProjectId = $("#hdnProjectId").val();
    var jobBidId = $(that).closest("tr").find(".jobBidId").val();
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/Project/DeleteJobBid?jobBidId=" + jobBidId;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    var _url = "/Project/AddProjectBidJobs?projectId=" + ProjectId;
                    window.location.href = _url;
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

function Calculation(that) {
    AddExtraMarkupInUnitPrice(that);

    $(that).closest("tr").find(".totalCost").val((parseFloat($(that).closest("tr").find(".qty").val())) * (parseFloat($(that).closest("tr").find(".rawUnitCost").val())));
    $(that).closest("tr").find(".totalPrice").val((parseFloat($(that).closest("tr").find(".qty").val())) * (parseFloat($(that).closest("tr").find(".unitPrice").val())));
}

function RemoveRow(that) {
    $(that).closest('tr').remove();
    NetProfit();
};

// SuperAdmin only Grid approve /reject
function ProjectApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common-project").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#IsCustomer").val(false);
        $("#modal-common-project .modal-title").text("Invoice Type");
        return;
    }
    var statuscode = 2;
    var _url = '/Project/ProjectApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { PQidS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                // var _url = "/Project/QuoteOptions?projectId=" + res.Data;
                var _url = "/Project/CreateQuote?projectId=" + res.Data;
                window.location.href = _url;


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

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
    $("#ProjectInvoiceType").val(1);

}

function CommonGridRefresh() {
    $('#ProjectGrid').data('kendoGrid').dataSource.read();
}

// SuperAdmin only Grid approve /reject
function ProjectReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#IsCustomer").val(false);
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/Project/ProjectApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ProjectGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function ProjectCustomerApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#IsCustomer").val(true);
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#modal-common #lblReason").text("Approval Reason");
        $("#modal-common .modal-title").text("Approve Reason");
        return;
    }
    var _url = '/Project/ProjectCustomerApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ProjectGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function ProjectCustomerReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#IsCustomer").val(true);
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var _url = '/Project/ProjectCustomerApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ProjectGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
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
                read: "/Project/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilterCustomerApproval(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/Project/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var IsCustomer = $("#IsCustomer").val();
    var txtReason = $('#modal-common #txtReason').val();
    var projectInvoiceType = $("#ProjectInvoiceType").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }

    var statuscode = 3;
    if (IsCustomer == "true") {
        var Id = $("#id").val();

        $.ajax({
            url: '/Project/ProjectCustomerApproveReject',
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: status, reason: txtReason, projectInvoiceType: projectInvoiceType },
            success: function (res) {
                if (res.Code == 200) {
                    $('#ProjectGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                    $("#txtReason").val("");
                    $("#ProjectInvoiceType").val(1);
                    $("#modal-common").modal('hide');
                    $("#modal-common-project").modal('hide');
                }
                else if (res.Code == 403) {
                    toastr.info(res.Message, "Info");
                    $("#txtReason").val("");
                    $("#ProjectInvoiceType").val(1);
                    $("#modal-common").modal('hide');
                    $("#modal-common-project").modal('hide');
                }
                else {
                    toastr.error(res.Message, "Error");
                    $("#txtReason").val("");
                }
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });

    }
    else {

        var pqIdS = [];

        if ($("#id").val() != "" && $("#id").val() != null) {
            pqIdS.push($("#id").val());
        } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
            pqIdS = $("#idsList").val().split(',');
        } else {
            toastr.error("Somthing went wrong.", "Error");
            return;
        }

        $.ajax({
            url: '/Project/ProjectApproveReject',
            type: 'POST',
            dataType: 'json',
            data: { PQidS: pqIdS, status: status, reason: txtReason, projectInvoiceType: projectInvoiceType },
            success: function (res) {
                if (res.Code == 200) {
                    CommonGridRefresh();
                    toastr.success(res.Message, "Success");
                    ClearCommonModal();
                    $("#ProjectInvoiceType").val(1);
                    $("#modal-common-project").modal('hide');
                } else if (res.Code == 300) {
                    CommonGridRefresh();
                    toastr.info(res.Message, "Info");
                    ClearCommonModal();
                } else if (res.Code == 424) {
                    CommonGridRefresh();
                    toastr.error(res.Message, "Error");
                    ClearCommonModal();
                }
                else if (res.Code == 403) {
                    toastr.info(res.Message, "Info");
                    ClearCommonModal();
                    $("#modal-common-project").modal('hide');
                }
                else {
                    toastr.error(res.Message, "Error");
                    ClearCommonModal();
                    $("#modal-common-project").modal('hide');

                }
                $('.checkAllJTList').prop('checked', false);
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });

    }

    $("#modal-common").modal('hide');
    $("#modal-common-project").modal('hide');
});

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchProject() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ProjectGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchProject();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ProjectGrid");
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

function ProjectValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    jQuery.validator.addClassRules('SupervisorIds', {
        required: true
    });
    $("#formProject").validate({
        ignore: "",
        rules: {
            ProjectName: { required: true, maxlength: 200 },
            Email: { required: true, maxlength: 50 },
            ProjectNumber: { maxlength: 100 },
            AepartmentNoOrSiteNo: { maxlength: 150 },
            FaxNo: { maxlength: 60 },
            //Phone: { required: true, maxlength: 20 },
            Phone: { maxlength: 10, regex: "^[0-9]{10}$" },
            ProjectNumber: { required: true, maxlength: 50 },
            CustomerId: { required: true },
            SupervisorId: { required: true },
            StartDate: { required: true },
            TargetCompleteDate: { required: true },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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
                $('#nav-tab a[href="#' + jQuery(validator.errorList[0].element).closest(".tab-pane").attr('id') + '"]').tab('show');  //As I understood that will focus on the second tab which has an error
            }
        },
    });
}


function Project1stValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formProject").validate({
        ignore: "",
        rules: {
            ProjectName: { required: true, maxlength: 200 },
            Email: { required: true, maxlength: 50 },
            ProjectNumber: { maxlength: 100 },
            AepartmentNoOrSiteNo: { maxlength: 150 },
            FaxNo: { maxlength: 60 },
            //Phone: { required: true, maxlength: 20 },
            Phone: { maxlength: 10, required: true, regex: "^[0-9]{10}$" },
            ProjectNumber: { required: true, maxlength: 50 },
            CustomerId: { required: true },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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
                $('#nav-tab a[href="#' + jQuery(validator.errorList[0].element).closest(".tab-pane").attr('id') + '"]').tab('show');  //As I understood that will focus on the second tab which has an error
            }
        },
    });
}

function ProjectJobItemValidation() {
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
    $("#formProjectJobItem").validate({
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

//$(document).on("change", ".rawUnitCost", function (e) {
//    CalculationSummary();
//});
//$(document).on("change", ".totalPrice", function (e) {
//    CalculationSummary();
//});

//$(document).on("change", ".totalPrice", function (e) {
//    CalculationSummary();
//});

$(document).on("change", "#TemplateId", function (e) {
    var TemplateId = $(this).val();
    var ProjectId = $("#ProjectId").val();
    if (TemplateId == undefined || TemplateId == '' || TemplateId == null) {
        return;
    }
    var _url = "/Project/GetTemplateData?temlateId=" + TemplateId + "&projectId=" + ProjectId;
    window.location.href = _url;

    //var viewModel = {
    //    TemlateId : TemplateId,
    //    ProjectId : ProjectId
    //}

    //$.ajax({
    //    url: '/Project/GetTemplateData',
    //    type: 'POST',
    //    data: { TDR: viewModel },
    //    success: function (result) {
    //    },
    //    error: function () {
    //        alert("error");
    //    }
    //});

});

$(document).on("change", "#TemplateBidId", function (e) {
    var TemplateId = $(this).val();
    var ProjectId = $("#hdnProjectId").val();
    if (TemplateId == undefined || TemplateId == '' || TemplateId == null) {
        return;
    }
    var _url = "/Project/GetTemplateDataForBidJob?temlateId=" + TemplateId + "&projectId=" + ProjectId;
    window.location.href = _url;

    //var viewModel = {
    //    TemlateId: TemplateId,
    //    ProjectId: ProjectId
    //}

    //$.ajax({
    //    url: '/Project/GetTemplateDataForBidJob',
    //    type: 'POST',
    //    data: { TDR: viewModel },
    //    success: function (result) {
    //    },
    //    error: function () {
    //        alert("error");
    //    }
    //});
});

function CalculationSummary() {
    var TotalRawsum = 0;
    var TotalPricesum = 0;
    $(".rawUnitCost").each(function (index, el) {
        TotalRawsum += parseFloat($(el).text())
    });
    $(".totalPrice").each(function (index, el) {
        TotalPricesum += parseFloat($(el).text())
    });

    $(".TotalRawUnitPrice").text(TotalRawsum);
    $(".TotalUnitPrice").text(TotalPricesum);
    $(".TotalQuantity").text($("#BidItemQty").val());
}

$(document).on("change", "#IsSubTotalOnly", function (e) {
    if ($(this).val() == "True") {
        $("#div1").show();
        $("#div2").hide();
    }
    else {
        $("#div1").hide();
        $("#div2").show();
    }
});

function show1() {
    document.getElementById('div1').removeClass("d-none");
    document.getElementById('div2').addClass("d-none");
}
function show2() {
    document.getElementById('div1').addClass("d-none");
    document.getElementById('div2').removeClass("d-none");
}

//function AddInToFleet(that) {
//    var ProjectId = $("#ProjectId").val();
//    var EmpId = $(that).closest('tr').find('.lstEmployee').val();
//    var Hours = $(that).closest('tr').find('.qty').val();
//    var RefId = $(that).closest('tr').find('.refId').val();
//    var _url = '/Project/AddEmployeeInToFleet';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        data: { employeeId: EmpId, hours: Hours, refId: RefId, projectId: ProjectId },
//        success: function (result) {
//            if (result != null && result != undefined && result != "") {
//                $('table#tblFleet > tbody  > tr').each(function (index, tr) {
//                    var trId = $(tr).attr("data-id");
//                    if (trId.toLowerCase() == RefId.toLowerCase()) {
//                        RemoveRow(tr);
//                    }

//                });
//                $('#tblFleet').append(result);
//            }
//        },
//        error: function () {
//            //toastr.error("Error while inserting data");
//        }
//    });

//}

//$(document).on("change", ".rateType", function (e) {
//    var ProjectId = $("#ProjectId").val();
//    var EmpId = $(this).closest('tr').find('.lstEmployee').val();
//    var Hours = $(this).closest('tr').find('.qty').val();
//    var RefId = $(this).closest('tr').find('.refId').val();
//    var _url = '/Project/AddEmployeeInToFleet';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        data: { employeeId: EmpId, hours: Hours, refId: RefId, projectId: ProjectId },
//        success: function (result) {
//            if (result != null && result != undefined && result != "") {
//                $('table#tblFleet > tbody  > tr').each(function (index, tr) {
//                    var trId = $(tr).attr("data-id");
//                    if (trId.toLowerCase() == RefId.toLowerCase()) {
//                        RemoveRow(tr);
//                    }

//                });
//                $('#tblFleet').append(result);
//            }
//        },
//        error: function () {
//            //toastr.error("Error while inserting data");
//        }
//    });
//});



$(document).on("click", "#btnEquipmentAssets", function (e) {
    if ($("#tblEquipmentAssets tr:last .lstAsset").val() == '') {
        toastr.info("Please select asset.", "Validation");
        return;
    }
    if ($("#tblEquipmentAssets tr:last .vendorQty").val() == '') {
        toastr.info("Please enter quantity.", "Validation");
        return;
    }

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditProjectEquipmentAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId, tabType: "Equipment" },
        success: function (result) {
            $('#tblEquipmentAssets').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


function EditEquipmentAssets(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditProjectEquipmentAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, tabType: "Equipment", templateProjectId: templateProjectId },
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
};


$(document).on("click", "#btnAddFleetAssets", function (e) {
    if ($("#tblFleetAssets tr:last .lstAsset").val() == '') {
        toastr.info("Please select asset.", "Validation");
        return;
    }
    if ($("#tblFleetAssets tr:last .vendorQty").val() == '') {
        toastr.info("Please enter quantity.", "Validation");
        return;
    }

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditFleetAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId, tabType: "Fleet" },
        success: function (result) {
            $('#tblFleetAssets').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


function EditFleetAssets(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditFleetAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, tabType: "Fleet", templateProjectId: templateProjectId },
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
};


$(document).on("click", "#btnAddHaulAssets", function (e) {
    if ($("#tblHaulAssets tr:last .lstAsset").val() == '') {
        toastr.info("Please select asset.", "Validation");
        return;
    }
    if ($("#tblHaulAssets tr:last .vendorQty").val() == '') {
        toastr.info("Please enter quantity.", "Validation");
        return;
    }

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditHaulAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId, tabType: "Haul" },
        success: function (result) {
            $('#tblHaulAssets').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditHaulAssets(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditHaulAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, tabType: "Haul", templateProjectId: templateProjectId },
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
};



$(document).on("click", "#btnAddServiceAssets", function (e) {
    if ($("#tblServiceAssets tr:last .lstAsset").val() == '') {
        toastr.info("Please select asset.", "Validation");
        return;
    }
    if ($("#tblServiceAssets tr:last .vendorQty").val() == '') {
        toastr.info("Please enter quantity.", "Validation");
        return;
    }

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditServiceAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId, tabType: "Service" },
        success: function (result) {
            $('#tblServiceAssets').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


function EditServiceAssets(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditServiceAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, tabType: "Service", templateProjectId: templateProjectId },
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
};


$(document).on("click", "#btnAddMaterialAssets", function (e) {
    if ($("#tblMaterialAssets tr:last .lstAsset").val() == '') {
        toastr.info("Please select asset.", "Validation");
        return;
    }
    if ($("#tblMaterialAssets tr:last .vendorQty").val() == '') {
        toastr.info("Please enter quantity.", "Validation");
        return;
    }

    var ProjectId = $("#ProjectId").val();
    var _url = '/Project/AddEditMaterialAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: ProjectId, tabType: "Material" },
        success: function (result) {
            $('#tblMaterialAssets').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditMaterialAssets(that) {
    var templateProjectId = $("#TemplateProjectId").val();
    var ProjectId = $("#TemplateProjectId").val();
    //if (ProjectId == undefined || ProjectId == "00000000-0000-0000-0000-000000000000")
    if (ProjectId != undefined || ProjectId != "00000000-0000-0000-0000-000000000000")
        ProjectId = $("#ProjectId").val();
    var Id = $(that).closest('tr').find('.id').val();
    var index = $(that).closest('tr').index();
    var _url = '/Project/AddEditMaterialAssets';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, projectId: ProjectId, tabType: "Material", templateProjectId: templateProjectId },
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
};



function GetAssignRawUnitCost(that, tableId) {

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
        url: '/Project/GetRawUnitCostForAsset',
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
    var ProjectId = $("#ProjectId").val();
    var assignAssetId = $(that).closest("tr").find(".lstAsset").val();
    var extraMarkup = $(that).closest("tr").find(".extraMarkup").val();
    var CustomerUOMID = $(that).closest("tr").find(".lstCustRateType").val();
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


    if (ProjectId == null || ProjectId == undefined || ProjectId == "" ||
        assignAssetId == null || assignAssetId == undefined || assignAssetId == "") {
        $(that).closest("tr").find(".unitPrice").val(0.00);
        TotalPriceCalculation(that);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { projectId: ProjectId, assignAssetId: assignAssetId, customerUOMId: CustomerUOMID, extraMarkup: extraMarkup },
        url: '/Project/GetUnitPriceForAsset',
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



function GetCustomerData() {
    var cusId = $("#CustomerId").val();
    var jobClassTypeId = $("#JobClassTypeId").val();
    var branchLocationId = $("#BranchLocationId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    if (jobClassTypeId == undefined || jobClassTypeId == "") {
        $('.divddlCusTax').addClass('d-none');
        $('#CustomerSalesTaxTypeId').val('');
        $('#TaxPercentage').val('0.0');
        return;
    }
    if (branchLocationId == undefined || branchLocationId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    var leaseId = $("#LeaseLocationId").val();

    var _url = '/Project/GetCustomerData';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, leaseLocId: leaseId, jobClassTypeId: jobClassTypeId, branchLocationId: branchLocationId },
        success: function (res) {
            if (res.Code == 200) {
                $("#CustomerSalesTaxTypeId").val(res.Data.CustomerSalesTaxTypeId);
                $("#TaxPercentage").val(parseFloat(res.Data.TaxPercentage).toFixed(3));
                var tax = $("#CustomerSalesTaxTypeId").val();
                if (tax == "4") {
                    $('.divddlCusTax').removeClass('d-none');
                }
                else {
                    $('.divddlCusTax').addClass('d-none');
                }

            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}


function GetCustomerDataTax() {
    var cusId = $("#CustomerId").val();
    var jobClassTypeId = $("#JobClassTypeId").val();
    var branchLocationId = $("#BranchLocationId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    if (jobClassTypeId == undefined || jobClassTypeId == "") {
        $('.divddlCusTax').addClass('d-none');
        $('#CustomerSalesTaxTypeId').val('');
        $('#TaxPercentage').val('0.0');
        return;
    }
    if (branchLocationId == undefined || branchLocationId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    var leaseId = $("#LeaseLocationId").val();

    var _url = '/Project/GetCustomerData';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, leaseLocId: leaseId, jobClassTypeId: jobClassTypeId, branchLocationId: branchLocationId },
        success: function (res) {
            if (res.Code == 200) {
                /*$("#CustomerSalesTaxTypeId").val(res.Data.CustomerSalesTaxTypeId);*/
                $("#TaxPercentage").val(parseFloat(res.Data.TaxPercentage).toFixed(3));
                var tax = $("#CustomerSalesTaxTypeId").val();
                if (tax == "4") {
                    $('.divddlCusTax').removeClass('d-none');
                }
                else {
                    $('.divddlCusTax').addClass('d-none');
                }

            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}

$(document).on("change", "#LeaseLocationId,#BranchLocationId,#JobClassTypeId", function (e) {
    GetCustomerData();
});

//$(document).on("change", "#JobClassTypeId", function (e) {

//    GetCustomerData();
//});


$(document).on("change", ".CCustomerSalesTaxTypeId", function (e) {
    if (parseInt($(this).val()) == 4) {
        $(".CdivddlCusTax").removeClass("d-none");
        $(".CdivCusTax").removeClass("d-none");
        var _url = '/Customer/FillCustomTaxRates';
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $(".CCustomTaxRatesId").empty();
                    $(".CCustomTaxRatesId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $(".CCustomTaxRatesId").append("<option attr-Tax='" + response.Data[i].TaxPercentage + "' value='" + response.Data[i].Id + "'>" + response.Data[i].CustomTaxName + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $(".CCustomTaxRatesId").empty();
                    $(".CCustomTaxRatesId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
    else {
        $(".CdivddlCusTax").addClass("d-none");
        $(".CdivCusTax").addClass("d-none");
    }
});

$(document).on("change", ".CCustomTaxRatesId", function (e) {
    var tax = 0;
    var element = $(this).find('option:selected');
    tax = element.attr("attr-Tax");
    if (tax != undefined && tax != null)
        tax = parseFloat(tax).toFixed(3) + " %";
    else
        tax = "0 %";
    $(".ClblCusTax").text(tax);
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
        GetEmployeeRate(that);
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
    }
    $(that).closest("tr").find(".isPerDiemSetting").val(true);


});


//$(document).on("change", "#CustomTaxRatesId", function (e) {
//    var tax = 0;
//    var element = $(this).find('option:selected');
//    tax = element.attr("attr-Tax");
//    if (tax != undefined && tax != null)
//        $("#TaxPercentage").val(tax);
//});


//$(document).on("change", "#CustomerSalesTaxTypeId", function (e) {
//    if ($('#CustomerSalesTaxTypeId').val() == '' || $('#CustomerSalesTaxTypeId').val() == undefined) {
//        $('#TaxPercentage').val(0.0);
//    }
//    if (parseInt($(this).val()) == 4) {
//        $(".divddlCusTax").removeClass("d-none");
//        $(".divCusTax").removeClass("d-none");
//        var _url = '/Customer/FillCustomTaxRates';
//        $.ajax({
//            url: _url,
//            type: "Get",
//            dataType: "json",
//            traditional: true,
//            contentType: "application/json; charset=utf-8",
//            success: function (response, Status, xhr) {
//                if (response.Code == 200 && response.Data != undefined) {
//                    $("#CustomTaxRatesId").empty();
//                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
//                    if (response.Data.length > 0) {
//                        for (var i = 0; i < response.Data.length; i++) {
//                            $("#CustomTaxRatesId").append("<option attr-Tax='" + response.Data[i].TaxPercentage + "' value='" + response.Data[i].Id + "'>" + response.Data[i].CustomTaxName + "</option>");
//                        }
//                        /*$("#ItemClassId").val(response.Data[0].Value);*/
//                    }
//                } else {
//                    $("#CustomTaxRatesId").empty();
//                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
//                }
//            },
//            error: function () {
//                //NotifyMsg("An error has occured!!!", "danger");
//            }
//        });
//    }
//    else {
//        $(".divddlCusTax").addClass("d-none");
//        $(".divCusTax").addClass("d-none");

//        if ($(this).val() == undefined || $(this).val() == '')
//            return;

//        if (parseInt($(this).val()) == 1) {
//            if ($("#CustomerId").val() == undefined || $("#CustomerId").val() == '')
//                return;
//        }

//        if (parseInt($(this).val()) == 2) {
//            if ($("#LeaseLocationId").val() == undefined || $("#LeaseLocationId").val() == '')
//                return;
//        }

//        if (parseInt($(this).val()) == 3) {
//            if ($("#BranchLocationId").val() == undefined || $("#BranchLocationId").val() == '')
//                return;
//        }

//        var cusId = $("#CustomerId").val();
//        var CustomerSalesTaxTypeId = $(this).val();
//        var leaseId = $("#LeaseLocationId").val();
//        var branchLocationId = $("#BranchLocationId").val();

//        var _url = '/JobTicket/GetTaxesByCustomerSalesTaxType';
//        $.ajax({
//            url: _url,
//            type: 'POST',
//            dataType: 'json',
//            data: { custId: cusId, CustomerSalesTaxTypeId: CustomerSalesTaxTypeId, leaseLocId: leaseId, branchLocationId: branchLocationId },
//            success: function (response, Status, xhr) {
//                if (response.Code == 200 && response.Data != undefined) {
//                    $("#TaxPercentage").val(response.Data);
//                }
//                else {
//                    $("#TaxPercentage").val(0);
//                }
//            },
//            error: function () {
//                //NotifyMsg("An error has occured!!!", "danger");
//            }
//        });
//    }
//});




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
};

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
        url: '/Project/GetCustomerUOM',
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


function GetCustomerUOMForEmployee(that) {
    var projectId = $("#ProjectId").val();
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
        data: { customerId: customerId, itemCodeId: itemCodeId, projectId: projectId },
        url: '/Project/GetCustomerUOMForEmployee',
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



function ProjectQuoteNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectQuoteNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ProjectQuoteCustomerNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectQuoteCustomerNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ProjectQuoteContactNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectQuoteContactNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ProjectTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ProjectBidQuotesValidation()
{
    var isValid = true;
    var startDate = $("#StartDate").val();
    var targetCompleteDate = $("#TargetCompleteDate").val();
    $("#spnStartDate").hide();
    $("#spnTargetCompleteDate").hide();
    if (startDate == "") {
        isValid = false;
        $("#spnStartDate").show();
    }
    if (targetCompleteDate == "") {
        isValid = false;
        $("#spnTargetCompleteDate").show();
    }
    return isValid;
}

function ExportBidQAllPages() {
    var request = GetGridDataSourceRequest("ProjectGrid");
    var dataSource = $("#ProjectGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/Project/ExportBidQuotesAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}

function SaveProjectQuoteGrid(e) {
    var grid = e.sender;

    setTimeout(function () {
        var resizedColumn = e.column;
        var newWidth = e.newWidth;

        var columnList = [];
        var allColumns = [];

        // Add resized column (if any)
        if (resizedColumn) {
            columnList.push({
                ColumnName: resizedColumn.field,
                DisplayName: resizedColumn.title,
                IsVisible: true,
                ColumnWidth: newWidth || resizedColumn.width
            });
        }

        // Add all columns to allColumns array
        grid.columns.forEach(function (col) {
            let colData = {
                ColumnName: col.field,
                DisplayName: col.title,
                IsVisible: col.hidden ? false : true,
                ColumnWidth: parseInt(col.width) || 100
            };
            allColumns.push(colData);
        });

        // Get updated sort info
        var sortInfo = grid.dataSource.sort();
        var sortColumn = null;
        var sortDir = null;

        if (sortInfo && sortInfo.length > 0) {
            sortColumn = sortInfo[0].field;
            sortDir = sortInfo[0].dir;

            // 🔁 Add sorted column to columnList if it's not already there
            var alreadyExists = columnList.some(c => c.ColumnName === sortColumn);
            if (!alreadyExists) {
                var sortedCol = grid.columns.find(c => c.field === sortColumn);
                if (sortedCol) {
                    columnList.push({
                        ColumnName: sortedCol.field,
                        DisplayName: sortedCol.title,
                        IsVisible: sortedCol.hidden ? false : true,
                        ColumnWidth: parseInt(sortedCol.width) || 100
                    });
                }
            }
        }

        var gridName = "ProjectQuote";


        $.ajax({
            url: '/Common/SaveGridColumnWidth',
            type: "POST",
            data: {
                columnList: columnList,
                allColumns: allColumns,
                gridName: gridName,
                sortColumn: sortColumn,
                sortDirection: sortDir
            },
            success: function (response) {
                if (response.Code == 200) {
                    //   toastr.success("Grid changes saved successfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    }, 100); // Allow Kendo to finish sorting first
}
function highlightSortedColumn(grid, columnName, isInitialRender) {
    // Remove existing highlights only for the current grid's headers
    let sortedField = GetHighlightInfoFromLocalStorage(grid, grid.wrapper.attr('id'));
    grid.wrapper.find(".k-grid-header .k-header").removeClass("sort-highlight");

    if (sortedField == null && isInitialRender == 1) {
        // Get the sorted field for the current grid
        let columnHeader = grid.wrapper.find(".k-grid-header th[data-field='" + columnName + "']");
        columnHeader.addClass("sort-highlight");
    }
    else {
        let columnHeader = grid.wrapper.find(".k-grid-header th[data-field='" + sortedField + "']");
        columnHeader.addClass("sort-highlight");
    }

}