$(document).ready()
{
    SupplierDetail_partialview();
}
function InsertUpdateParty() {
    var partyID = $('#txtPartyID').val();
    var partyTypeID = $('#ddlPartyTypeID').val();
    var firstName = $('#txtFirstName').val();
    var lastName = $('#txtLastName').val();
    var companyName = $('#txtCompanyName').val();
    var phoneNumber = $('#txtPhoneNumber').val();
    var email = $("#txtEmail").val();
    var partyStatusID = $("#ddlPartyStatus").val();
    var address = $('#txtAddress').val();

    if ($('#txtFirstName').val() == "") {
        $.notify('Enter First Name', { position: "top center", className: "warn" });
    }
    else if ($('#txtLastName').val() == "") {
        $.notify('Enter Last Name', { position: "top center", className: "warn" });
    }
    else if ($('#txtCompanyName').val() == "") {
        $.notify('Enter Company Name', { position: "top center", className: "warn" });
    }
    else if ($('#txtPhoneNumber').val() == "") {
        $.notify('Enter Phone Number', { position: "top center", className: "warn" });
    }
    else if ($('#txtEmail').val() == "") {
        $.notify('Enter Email', { position: "top center", className: "warn" });
    }
    else if ($('#txtAddress').val() == "") {
        $.notify('Enter Address', { position: "top center", className: "warn" });
    }
    else if ($('#ddlPartyTypeID').val() == "-1") {
        $.notify('Select Party Type', { position: "top center", className: "warn" });
    }
    else if ($('#ddlPartyStatus').val() == "-1") {
        $.notify('Select Party Status', { position: "top center", className: "warn" });
    }
    else {
        $.ajax({
            url: "/ManageSupplier/AddSupplier",
            data: JSON.stringify({
                PartyID: partyID,
                PartyTypeID: partyTypeID,
                FirstName: firstName,
                LastName: lastName,
                PhoneNumber: phoneNumber,
                CompanyName: companyName,
                Email: email,
                Address: address,
                PartyStatusID: partyStatusID

            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $response = JSON.parse(data.Response);
                if ($response.pFlag == "1") {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "success" });
                    SupplierDetail_partialview();
                    ClearFeilds();
                }
                else {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "error" });
                }
            }
        });
    }
}

function SupplierDetail_partialview() {
    $('#loading-image').show();
        $.ajax({
            url: "/ManageSupplier/GetSupplierList",
            data: JSON.stringify({
            }),
            type: "POST",
            dataType: "html",
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            $('#SupplierDetail_partialview').empty().html(data);
        });
            $('#loading-image').hide();
    }
   
function DeleteSupplier(partyID) {
    swal({
        title: "Enter Password!",
        type: "input",
        inputType: "password",
        showCancelButton: true,
        closeOnConfirm: false,
        inputPlaceholder: "Enter Password"
    }, function (inputValue) {
        if (inputValue === false)
            return false;
        if (inputValue === "") {
            swal.showInputError("You need to write password!");
            return false
        }
        if (inputValue === "I88") {
            $.ajax({
                url: "/ManageSupplier/DeleteParty",
                data: JSON.stringify({
                    partyID: partyID
                }),
                type: "POST",
                dataType: "json",
                contentType: 'application/json; charset=utf-8'
            }).done(function (data) {
                if (data.Success == true) {
                    $response = JSON.parse(data.Response);
                    if ($response.pFlag == "1") {
                        swal('Deleted!', $response.pFlag_Desc, "success");
                        SupplierDetail_partialview();
                    }
                    else {
                        swal('Failed!', $response.pFlag_Desc, "error");
                    }
                }
            });
        }
        else
            swal('Failed!', 'Incorrect Password', "error");
    });
};



$(document).on('click', '.EditSupplier', function (event) {
    ClearFeilds();
    $('#txtPartyID').val($(this).attr('data-partyid'));
    $('#ddlPartyTypeID').val($(this).attr('data-partytypeid'));
    $('#txtFirstName').val($(this).attr('data-firstname'));
    $('#txtLastName').val($(this).attr('data-lastname'));
    $('#txtCompanyName').val($(this).attr('data-company'));
    $('#txtPhoneNumber').val($(this).attr('data-phone'));
    $("#txtEmail").val($(this).attr('data-email'));
    $("#ddlPartyStatus").val($(this).attr('data-partystatusid'));
    $('#txtAddress').val($(this).attr('data-address'));
    $('#ddlPartyTypeID').prop("disabled", true);
});

function ClearFeilds() {
    $('#txtPartyID').val("0");
    $('#ddlPartyTypeID').val("-1");
    $('#txtFirstName').val(null);
    $('#txtLastName').val(null);
    $('#txtCompanyName').val(null);
    $('#txtPhoneNumber').val(null);
    $("#txtEmail").val(null);
    $("#ddlPartyStatus").val("-1");
    $('#txtAddress').val(null);
    $('#ddlPartyTypeID').prop("disabled", false);

}
