$(document).ready(function () {

    $(".removelogo").click(function () {
        $(this).parent('div').parent('div').find('.logodelete').hide();
        $("#logofile").val('');
        $('#LogoImageUrl').val('');
    });


    $(document).on("change", "#StateId", function (e) {
        var _url = '/BranchLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CountryId").empty();
                    $("#CountryId").append("<option value>-- Select --</option>");
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CountryId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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

    $(document).on("change", "#CountryId", function (e) {
        var _url = '/BranchLocation/FillCityDdl?countyId=' + $(this).val();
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
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("submit", "#formCompanyProfile", function (e) {
        CompanyProfileValidation();
        e.preventDefault();

        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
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
                    localStorage.setItem("LogoImageUrl", res.Data);
                    window.location.href = "/HR";
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

});

function CompanyProfileValidation() {

    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter Valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');
    $("#formCompanyProfile").validate({
        ignore: "",
        rules: {
            CompanyName: { required: true, maxlength: 150 },
            Email: { required: true, email: true, maxlength: 50 },
            Address: { required: true, maxlength: 250 },
            PhoneNo: { maxlength: 10, regex:"^[0-9]{10}$"},
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
            Industry: { maxlength: 255 },
            Website: { maxlength: 100 },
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



//var loadFile = function (event) {
//    $('.logodelete').show();
//    var output = document.getElementById('logooutput');
//    output.src = URL.createObjectURL(event.target.files[0]);
//    output.onload = function () {
//        URL.revokeObjectURL(output.src) // free memory
//    }
//};

var loadFile = function (event) {
    $('.logodelete').show();
    var output = document.getElementById('logooutput');
    var previousSrc = output.src;  // Store the current image source
    var file = event.target.files[0];

    if (file) {
        var reader = new FileReader();

        reader.onload = function (e) {
            var img = new Image();
            img.onload = function () {
                // Check dimensions
                if (img.width <= 220 && img.height <= 54) {
                    output.src = e.target.result; // Display the image
                    URL.revokeObjectURL(output.src); // Free memory
                } else {
                    toastr.info('Invalid image dimensions. Please upload an image with dimensions 220x54 or less.','Validation');

                    // Reset the file input element
                    resetFileInput(fileInput);

                    //// Clear the file input (for re-upload)
                    file.value = '';

                    output.src = previousSrc;  // No change to the image source
                    $('.logodelete').hide(); // Hide the delete button or handle accordingly
                }
            };
            img.src = e.target.result;
        };

        reader.readAsDataURL(file);
    }
};


// Helper function to reset file input
function resetFileInput(inputElement) {
    // Create a clone of the file input and replace the old one
    var newInput = inputElement.cloneNode(true);
    inputElement.parentNode.replaceChild(newInput, inputElement);
    newInput.addEventListener('change', loadFile); // Re-attach the event listener
}
