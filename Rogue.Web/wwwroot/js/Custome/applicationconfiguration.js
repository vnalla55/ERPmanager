$(document).ready(function () {

    $(".removelogo").click(function () {
        $(this).parent('div').parent('div').find('.logodelete').hide();
        $("#logofile").val('');
        $('#LogoUrl').val('');
    });

    $(document).on("click", "#resetdefault", function (e) {
        if (!confirm('Are you sure, you want to set default theme color?')) {
            return;
        }
        var Id = $("#Id").val();
        $.ajax({
            url: '/ApplicationConfiguration/ResetDefault',
            type: 'POST',
            dataType: 'json',
            data: { id: Id },
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                    window.location.href = "/configuration";
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });
    });

    $(document).on("submit", "#formAppConfiguration", function (e) {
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
                    //localStorage.setItem("LogoUrl", res.Data);
                    window.location.href = "/configuration";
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

    $("#formAppConfiguration").validate({
        ignore: "",
        rules: {
            HeaderColor: { required: true, maxlength: 7 },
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
                    toastr.info('Invalid image dimensions. Please upload an image with dimensions 220x54 or less.', 'Validation');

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
