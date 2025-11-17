

$(document).ready(function () {

    $(document).on("change", "#IsDefaultTemplate", function (e) {
        if ($(this).val() == "True") {
            $("#divDefault").show();
            $("#divWithoutItem").hide();
        }
        else {
            $("#divDefault").hide();
            $("#divWithoutItem").show();
        }
    });

    $(document).on("submit", "#formCreateQuote", function (e) {
        CreateQuoteValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    if ($('#IsDefaultTemplate:checked').val().toLowerCase() == "false") {
                        var k = 0;
                        $('#tblWithoutItem > tbody  > tr').each(function (index, tr) {
                            var bidclass = $(tr).find('.bidclasscustom').val();
                            var bidclassqty = $(tr).find('.bidclassqty').text().trim().replace('$', '');
                            var bidclasstotal = $(tr).find('.bidclasstotal').text().trim().replace('$', '');
                            var bidclasstax = $(tr).find('.bidclasstax').text().trim().replace('$', '');
                            arr.push({ name: "BidClasses[" + k + "].BidClass", value: bidclass, type: "string" });
                            arr.push({ name: "BidClasses[" + k + "].Qty", value: bidclassqty, type: "int" });
                            arr.push({ name: "BidClasses[" + k + "].Total", value: bidclasstotal, type: "decimal" });
                            arr.push({ name: "BidClasses[" + k + "].Tax", value: bidclasstax, type: "decimal" });
                            k++;
                        });
                    }
                    else {
                        $('#divDefault .tblbidclasses').each(function (indexClass, bidClassTable) {
                            // Get the BidClass name from .bidclasscstm
                            var bidClassName = $(bidClassTable).find('th .bidclasscstm').text().trim();
                            // Find the corresponding table for this BidClass
                            /* var table = $(bidClassDiv).next('.table-responsive').find('tbody');*/
                            var table = $(bidClassTable).next('.table-responsive').find('tbody');

                            // Get the BidClass SubTotal from the last row of the table
                            var bidClassTotal = table.find('.bidclasstotal').text().trim().replace('$', '');

                            // Add the BidClass level data
                            arr.push({ name: "BidClasses[" + indexClass + "].BidClass", value: bidClassName, type: "string" });
                            arr.push({ name: "BidClasses[" + indexClass + "].SubTotal", value: bidClassTotal, type: "decimal" });

                            // Now find and iterate over each BidItem in this BidClass table
                            table.find('tr').each(function (indexItem, bidItemRow) {
                                // Skip the subtotal row by checking if it contains .biditemunitprice
                                if ($(bidItemRow).find('.biditemunitprice').length > 0) {
                                    var bidItem = $(bidItemRow).find('.biditemcustom').val();
                                    var bidItemQty = $(bidItemRow).find('.biditemqty').text();
                                    var bidItemUnitPrice = $(bidItemRow).find('.biditemunitprice').text().trim().replace('$', '');
                                    var bidItemTotal = $(bidItemRow).find('.biditemtotal').text().trim().replace('$', '');

                                    // Add BidItem level data
                                    arr.push({ name: "BidClasses[" + indexClass + "].BidItems[" + indexItem + "].BidItem", value: bidItem, type: "string" });
                                    arr.push({ name: "BidClasses[" + indexClass + "].BidItems[" + indexItem + "].Qty", value: bidItemQty, type: "int" });
                                    arr.push({ name: "BidClasses[" + indexClass + "].BidItems[" + indexItem + "].UnitPrice", value: bidItemUnitPrice, type: "decimal" });
                                    arr.push({ name: "BidClasses[" + indexClass + "].BidItems[" + indexItem + "].Total", value: bidItemTotal, type: "decimal" });
                                }
                            });

                        });

                    }

                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200 && res.Data!=null) {
                    var sendQuoteUrl = "/Project/GetSendQuoteDetail?ProjectId=" + res.Data.ProjectId + "&quotePdfUrl=" + res.Data.QuotePdfUrl + "&email=" + res.Data.CustomerEmail ;
                    location.href = sendQuoteUrl;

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

});

function CreateQuoteValidation() {
    $("#formCreateQuote").validate({
        ignore: "",
        rules: {
            Email: { required: true, email: true, maxlength: 50 },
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
