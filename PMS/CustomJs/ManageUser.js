$(document).ready()
{
    //GetAllRoles();
    //GetAllShifts();
    Getusers_partialView();
}

var userid = '0';
var usercode = '0';
var username = '0';
var password = '0';
var roleid = '0';
var rolename = '0';
var remarks = '0';
var rolename = '0';
var remarks = '0';
var status = '0';

function RegularExpressionValidation(roleName) {
    var regex = new RegExp("^[a-zA-Z ]+$");

    if (!regex.test(roleName)) {
        console.log("Please Enter Letters Only");
        return false;

    }
    return true;
}

function AddUsers() {
    //ClearColor();
    var UserID = '0';
    if (userid != '0') { UserID = userid; }
    var UserID = $('#txtUserID').val();
    var UserName = $('#txtNewUserName').val();
    var Password = $('#txtNewPassword').val();
    var Description = $('#txtNewUserDesc').val();
    var RoleID = $('#Users_Roles_Dropdown').val();
    var ShiftID = $('#Users_Shift_Dropdown').val();
    var StatusId = $('#Users_status_Dropdown_new').val();
    var SessionId = '1';

    if ($('#txtNewUserName').val() == "") {
        $('#txtNewUserName').css('border-color', 'red');
        $.notify('Please Enter User Name', { position: "top center", className: 'error' });

    }

    else if ($('#txtNewPassword').val() == "") {
        $('#txtNewPassword').css('border-color', 'red');
        $.notify('Please Enter Password', { position: "top center", className: 'error' });
    }

    else if ($('#txtNewUserDesc').val() == "") {
        $('#txtNewUserDesc').css('border-color', 'red');
        $.notify('Please Enter Description', { position: "top center", className: 'error' });
    }


    else if ($('#Users_Roles_Dropdown').val() == "") {

        $('#Users_Roles_Dropdown').css('border-color', 'red');
        $.notify('Please Select A user Role', { position: "top center", className: 'error' });
    }
    else if ($('#Users_Shift_Dropdown').val() == "?") {
        $('#Users_Shift_Dropdown').css('border-color', 'red');
        $.notify('Please Select User Shift', { position: "top center", className: 'error' });
    }


    else {
        $.ajax({
            url: "/ManageUser/AddNewUsers",
            data: JSON.stringify({

                UserID: UserID,

                UserName: UserName,
                Password: Password,
                Description: Description,
                RoleID: RoleID,
                shiftid: ShiftID,
                StatusId: StatusId,
                SessionId: SessionId


            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {

            if (data.Success) {
                $response = JSON.parse(data.UserList);

                if ($response[0].pFlag == 1) {
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: 'success' });
                    Getusers_partialView();

                } else {
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: "error" });

                }
                ClearFeilds();


            }

            else if (data.ErrorMessage.length > 0) {
                console.log(data.ErrorMessage);
            }

        })
            .always(function () {
                $('.IcmOverlaySpinner').hide();

            });
    }
}

function GetAllRoles() {
    $('#Users_Roles_Dropdown').empty();
    $('#Users_Roles_Dropdown').append('<option value="?" selected="selected">Select Role</</option>');

    $.ajax({
        url: "/Admin/Manage_role_previlieges_combo_controller",
        data: JSON.stringify({}),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {

        if (data.Success) {

            $response = JSON.parse(data.RoleList);
            var options = $("#Users_Roles_Dropdown");
            var rowCount = $response.length;
            for (var i = 0; i < rowCount; i++) {
                $('#Users_Roles_Dropdown')
                    .append($('<option>', { value: $response[i].role_id })
                        .text($response[i].role_name));

            }
            for (var i = 0; i < rowCount; i++) {
                $('#Users_Roles_Dropdown_edit')
                    .append($('<option>', { value: $response[i].role_id })
                        .text($response[i].role_name));
            }
            $("#Users_Roles_Dropdown").val("?");
        }
        else if (data.ErrorMessage.length > 0) {
            console.log(data.ErrorMessage);
        }

    })
        .always(function () {
            $('.IcmOverlaySpinner').hide();

        });

}

function EditUsers() {
    ClearColor();
    $('#messagebox_edit').css('display', 'none');
    $('#messagebox1_edit').css('display', 'none');

    var UserID = userid;


    var UserName = $('#txtNewUserName_Edit').val();
    var Password = $('#txtNewPassword_Edit').val();
    var Description = $('#txtNewUserDesc_Edit').val();


    var RoleID = $('#Users_Roles_Dropdown_edit').val();

    var shiftid = $('#Users_Shift_Dropdown').val();
    var StatusId = $('#Users_status_Dropdown').val();
    var SessionId = '1';


    $.ajax({
        url: "/Admin/AddNewUsers",
        data: JSON.stringify({

            UserID: UserID,

            UserName: UserName,
            Password: Password,
            Description: Description,
            RoleID: RoleID,
            shiftiD: shiftid,
            StatusId: StatusId,
            SessionId: SessionId

        }),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {

        if (data.Success) {
            $response = JSON.parse(data.UserList);


            if ($response[0].pFlag == 1) {
                $.notify($response[0].pFlag_Desc, { position: "top center", className: "success" });
                Getusers_partialView();
                ClearFeilds();

            } else {
                $.notify($response[0].pFlag_Desc, { position: "top center", className: 'error' });
            }

        }

        else if (data.ErrorMessage.length > 0) {
            console.log(data.ErrorMessage);
        }

    })
        .always(function () {
            $('.IcmOverlaySpinner').hide();
        });
}

function Getusers_partialView() {

    var roleid = 0;/*$('#ManageUsersDropDown').val();*/

    $('.IcmOverlaySpinner').show();
    $.ajax({
        url: "/ManageUser/ManageUsers_PartialView",
        data: JSON.stringify({
            RoleID: roleid
        }),
        type: "POST",
        dataType: 'html',
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {

        $('#ManageUsers_PartialView').html(data);

    })
        .always(function () {
            $('.IcmOverlaySpinner').hide();

        });

}
function ManageUsers_partialView() {



    $('.IcmOverlaySpinner').show();
    $.ajax({
        url: "/ManageUser/ManageUsers",
        data: JSON.stringify({
            RoleID: roleid
        }),
        type: "POST",
        dataType: 'html',
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {

        //$('#ManageUsers_PartialView').html(data);

    })
        .always(function () {
            $('.IcmOverlaySpinner').hide();

        });

}

$(document).on('click', '.EditUser', function (event) {
    console.log("clicked");

    $('#txtNewUserName').val($(this).attr('data-user-name'));

    $('#txtNewPassword').val($(this).attr('data-password'));

    $('#txtNewUserDesc').val($(this).attr('data-remarks'));

    var roleid = $(this).attr('data-Role-id');
    $('#Users_Roles_Dropdown').val($(this).attr('data-Role-id'));


    var shiftid = $(this).attr('data-usershift-id');
    $('#Users_Shift_Dropdown').val($(this).attr('data-usershift-id'));

    
    $('#Users_status_Dropdown_new').val($(this).attr('data-status-id'));
    $('#txtUserID').val($(this).attr('data-user-id'));
    userid = $(this).attr('data-user-id');
    //GetAllRoles(roleid);
});

function ClearFeilds() {

    $('#txtNewUserName').val('');
    $('#txtNewPassword').val('');
    $('#txtNewUserDesc').val('');

    $('#Users_Roles_Dropdown').val('?');
    $('#Users_Shift_Dropdown').val('?');
    $('#Users_status_Dropdown_new').val('0');


    $('#txtNewUserName').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $('#txtNewPassword').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $('#txtNewUserDesc').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });

    $('#Users_Roles_Dropdown').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $('#Users_Shift_Dropdown').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $('#Users_status_Dropdown_new').css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $('#messagebox_edit').empty();
    $('#success-message_edit').empty();

    userid = 0;
}

function GetAllShifts() {
    $('#Users_Shift_Dropdown').empty();
    $('#Users_Shift_Dropdown').append('<option value="?" selected="selected">Select Shift</</option>');

    $('#Users_Shift_Dropdown_edit').empty();
    $('#Users_Shift_Dropdown_edit').append('<option value="?" selected="selected">Select Shift</</option>');

    $.ajax({
        url: "/Admin/Manage_Usershift_combo_controller",
        data: JSON.stringify({}),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {

        if (data.Success) {

            $response = JSON.parse(data.RoleList);
            var options = $("#Users_Shift_Dropdown");
            var rowCount = $response.length;


            for (var i = 0; i < rowCount; i++) {
                $('#Users_Shift_Dropdown')
                    .append($('<option>', { value: $response[i].shiftid })
                        .text($response[i].shiftname));

            }
            for (var i = 0; i < rowCount; i++) {
                $('#Users_Shift_Dropdown_edit')
                    .append($('<option>', { value: $response[i].shiftid })
                        .text($response[i].shiftname));

            }

        }
        else if (data.ErrorMessage.length > 0) {
            console.log(data.ErrorMessage);
        }

    })
        .always(function () {
            $('.IcmOverlaySpinner').hide();

        });

}

function ClearColor() {
    $("input").css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
    $("select").css({ 'border': '#d2d6de', 'border-width': '1px', 'border-style': 'solid' });
}