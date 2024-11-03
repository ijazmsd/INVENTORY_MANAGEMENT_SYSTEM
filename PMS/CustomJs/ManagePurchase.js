$(document).ready()
{
    SupplierDropDown();
    PurchaseDetail_PartialView(0);
}

function PurchaseDetail_PartialView(PurchaseID) {
    $('#loading-image').show();
    $.ajax({
        url: "/ManagePurchase/PurchaseDetail_PartialView",
        data: JSON.stringify({
            PurchaseID: PurchaseID
        }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#PurchaseDetail_PartialView').empty().html(data);
        CalculateTotal();
        $('#loading-image').hide();
    });
}
function StockInfromationDetail_PartialView() {
   
    $('#loading-image').show();
    $.ajax({
        url: "/ManagePurchase/StockInfromationDetail_PartialView",
        data: JSON.stringify({
           
        }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#StockinformationDetail_PartialView').empty().html(data);
        $('#loading-image').hide();
        CalculateTotal();
       
    });
}

function PurchaseList_PartialView() {
        $('#loading-image').show();
    $.ajax({
        url: "/ManagePurchase/PurchaseList_PartialView",
        data: JSON.stringify({
        }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#PurchaseList_PartialView').empty().html(data);
        $('#loading-image').hide();
    });
}

//Dropdown
function SupplierDropDown() {
    $.ajax({
        url: "/ManagePurchase/GetSupplierDropdown",
        data: JSON.stringify({
        }),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $response = data.Suppliers;
        var rowCount = $response.length;
        for (var i = 0; i < rowCount; i++) {
            $('#ddlsupplier')
                .append($('<option>', { value: $response[i].SupplierId})
                    .text($response[i].SupplierFullName));
        }
        $("#ddlsupplier").val("0");
        Select2DropDownLoading();
        ProductDropDown();
    });
}

function ProductDropDown() {
    $.ajax({
        url: "/ManagePurchase/GetProductDropdown",
        data: JSON.stringify({
        }),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $response = data.Products;
        var rowCount = $response.length;
        for (var i = 0; i < rowCount; i++) {
            $('#ddlproduct')
                .append($('<option>', { value: $response[i].ProductID })
                    .text($response[i].ProductName));
        }
        $("#ddlproduct").val("0");
        Select2DropDownLoading();
    });
}

$("#ddlproduct").change(function () {
    var ProductID = $("#ddlproduct").val();
    $('#loading-image').show();
    $.ajax({
        url: "/ManagePurchase/GetProductDropdown",
        data: JSON.stringify({
            ProductID: ProductID
        }),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $response = data.Products;
        if ($response.length > 0) {
            $('#txtpurchaseprice').val($response[0].PurchasePrice);
            $('#txtsaleprice').val($response[0].SalePrice);
        }
        Select2DropDownLoading();
        $('#loading-image').hide();
    });
});

function PurchaseItems() {
    var productname = $('#ddlproduct option:selected').text();
    var ProductId = $('#ddlproduct').val();
    var Quantity = $('#txtquantity').val();
    var SalePrice = parseFloat($('#txtsaleprice').val());
    var PurchasePrice = parseFloat($('#txtpurchaseprice').val());
    //var Discount = parseFloat($('#txtdiscount').val());
    var Bonus = $('#txtbonus').val();
    if (Bonus == null || Bonus == "") {
        Bonus = 0;
    }
    if ($('#ddlproduct').val() === "0") {
        $.notify('Please Select Product', { position: "top center", className: 'error' });
    }
    else if (parseInt(Bonus) > parseInt(Quantity)) {
        $.notify('Quantity Is Greater Then Bonus!', { position: "top center", className: 'error' });
    }
    else if ($('#txtquantity').val() === "") {
        $.notify('Please Enter Quantity', { position: "top center", className: 'error' });
    }
    else {
        $('.removerow').remove();
        var NetTotal = BonusCalculation(PurchasePrice, Bonus, Quantity);

        var RowExist = 0;
        var txtPurchaseDetailQuantity = null;
        var txtPurchaseDetailBonus = null;
        var CurrentRow = null;
        //Check if Row Already Exist
        $("#TablePurchaseCart tbody tr").each(function (index, element) {
            var detail = $(element).attr('data-productid');
            if (detail == ProductId) {
                txtPurchaseDetailQuantity = $(element).find('td:eq(3)').text();
                txtPurchaseDetailBonus = $(element).find('td:eq(4)').text();
                RowExist = 1;
                CurrentRow = element;
            }
        });

        if (RowExist === 1) {
            var quantity = parseInt(txtPurchaseDetailQuantity) + parseInt(Quantity);
            var bonus = parseInt(txtPurchaseDetailBonus) + parseInt(Bonus);
            //var discountprice = DiscountPercentage($(CurrentRow).attr('data-Bonus'), Discount);
            NetTotal = BonusCalculation($(CurrentRow).attr('data-PurchasePrice'), bonus, quantity);
             //= parseInt(discountprice * quantity);
            $(CurrentRow).find('.Quantity').text(quantity);
            $(CurrentRow).find('.NetTotal').text(NetTotal);
            $(CurrentRow).find('.Bonus').text(bonus);
            $(txtPurchaseDetailQuantity).trigger("change");
            $(CurrentRow).closest('tr').removeClass('bg-info');
            $(CurrentRow).closest('tr').addClass('PurchaseDetailRow');
        }
        else {
            var row = '<tr  class="PurchaseDetailRow"  data-product_name="' + productname + '" data-productid="' + ProductId + '" data-PurchasePrice="' + PurchasePrice + '" data-SalePrice="' + SalePrice + '" data-Bonus="' + Bonus + '"><td><span>' + productname + '</span></td><td><span>' + PurchasePrice + '</span></td><td><span>' + SalePrice + '</span></td><td><span class="Quantity">' + Quantity + '</span></td><td><span class="Bonus">' + Bonus + '</span></td><td><span class="subtotal NetTotal">' + NetTotal + '</span></td><td><a href="javascript:void(0)"><span class="expencespan RemovePurchaseDetailRow">Delete</span></a></td></tr>';
            $('#TablePurchaseCart tbody').append(row);
        }

        if ($('#ItemsNum span,#ItemsNum2 span').text() == "") {
            $('#ItemsNum span,#ItemsNum2 span').text(0);
        }
        else {
            var items = parseInt($('#ItemsNum span').text());
            $('#ItemsNum span,#ItemsNum2 span').text("0");
            var inc = items + parseInt(Quantity);
            $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
        }
        CalculateTotal();
        ClearProduct();
    }
};

//*************************Purchase Payment*****************************//

function AddPurchasePayment() {
    var PurchaseID = $('#txtPurchaseId').val();
    var Paid = $('#Paid').val();
    var PaidMethodID = $('#paymentMethod').val();
    var Change = $('#ReturnChange span').text();
    if ($('.PurchaseDetailRow').length > 0) {
        $.notify("Save the sale first!", { position: "top center", className: 'error' });
    }
    else if ($('#Paid').val() === "") {
        $('#Paid').css('border-color', 'red');
        $.notify('Please Enter Payed Amount', { position: "top center", className: 'error' });
    }
    else {
        $('#AddPurchase').modal('hide');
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
                    url: "/ManagePurchase/AddPurchaseWithPayment",
                    data: JSON.stringify({
                        PurchaseID: PurchaseID,
                        PaidAmount: Paid,
                        Change: Change,
                        PaymentModeID: PaidMethodID,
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
                            swal($response.pFlag_Desc, "success");
                            PurchaseList_PartialView();
                        } else {
                            swal('Failed!', $response.pFlag_Desc, "error");
                        }
                    }
                });
            }
            else
                swal('Failed!', 'Incorrect Password', "error");
        });
    }
}

//*************************Purchase*****************************//

function purchaseBtn() {
    if ($(".removerow").length != 0) {
        $.notify("Select the Purchase first!", { position: "top center", className: 'error' });
    }
    else if ($("#ddlsupplier").val() == "0" || $("#ddlsupplier").val() == null) {
        $.notify("Select the Supplier first!", { position: "top center", className: 'error' });
    }
    else {
        var myobjlist = [];
        var PurchaseID = $('#txtPurchaseId').val();
        var SupplierID = $('#ddlsupplier').val();
        var Tax = $('.TAX').val();
        var TaxAmount = $('.TAX').val().indexOf('%') != -1 ? parseFloat($('#taxValue').text()) : $('.TAX').val();
        var Discount = $('.Remise').val();
        var DiscountAmount = $('.Remise').val().indexOf('%') != -1 ? parseFloat($('#RemiseValue').text()) : $('.Remise').val();
        var currentdate = new Date();
        var datetime = "" + currentdate.getDate() + "/"
            + (currentdate.getMonth() + 1) + "/"
            + currentdate.getFullYear() + " "
            + currentdate.getHours() + ":"
            + currentdate.getMinutes() + ":"
            + currentdate.getSeconds();
        var Subtotal = $('#Subtot').text();
        var Total = $('#total').text();
        if ($('#Paid').val() == "") {
            var Paid = "0";
        }
        else
            Paid = $('#Paid').val();
        var PaidMethod = $('#ddlpaymentmode').val();
        var Change = $('#ReturnChange span').text();
        var TotalItems = $('#ItemsNum span').text();
        $('#TablePurchaseCart tbody tr').each(function (index, value) {
            var ManagePurchaseDetailList = new Object();
            ManagePurchaseDetailList.PurchaseDetailId = $(this).attr('data-purchasedetailid');
            ManagePurchaseDetailList.ProductID = $(this).attr('data-productid');
            ManagePurchaseDetailList.Quantity = parseInt($(this).find('td:eq(3)').text());
            ManagePurchaseDetailList.SalePrice = $(this).attr('data-SalePrice');
            ManagePurchaseDetailList.PurchasePrice = $(this).attr('data-PurchasePrice');
            ManagePurchaseDetailList.Bonus = parseInt($(this).find('td:eq(4)').text());;
            ManagePurchaseDetailList.NetTotal = $(this).find(".NetTotal").text();
            myobjlist.push(ManagePurchaseDetailList);
        });
        $.ajax({
            url: "/ManagePurchase/AddPurchase",
            data: JSON.stringify({
                PurchaseID: PurchaseID,
                TotalItems: TotalItems,
                SubTotal: Subtotal,
                Total: Total,
                PaidAmount: Paid,
                Change: Change,
                SupplierID: SupplierID,
                Tax: Tax,
                TaxAmount: TaxAmount,
                Discount: Discount,
                DiscountAmount: DiscountAmount,
                PaymentModeID: PaidMethod,
                PurchaseDetailList: myobjlist
            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $response = JSON.parse(data.Response);
                if ($response[0].pFlag == "1") {
                    $('#txtPurchaseId').val($response[0].transactionId);
                    TransactionNo = $response[0].transactionNo;
                    $('#TablePurchaseCart tbody tr').each(function (index, value) {
                        $(this).removeClass('PurchaseDetailRow');
                        $(this).addClass('bg-info');
                    });
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: "success" });
                }
                else {
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: "error" });
                }
            }
        });
    }
}

$(document).on('click', '.EditPurchase', function (event) {
    Clear();
    ClearProduct();

    var PurchaseID = $(this).attr('data-purchaseid');
    $('#txtPurchaseId').val($(this).attr('data-purchaseid'));
    $('#ddlsupplier').val($(this).attr('data-supplierid')).trigger('change');
    $('.TAX').val($(this).attr('data-tax'));
    $('#taxValue').text($(this).attr('data-taxamount'));
    $('.Remise').val($(this).attr('data-discount'));
    $('#RemiseValue').text($(this).attr('data-discountamount'));
    $('#Subtot').text($(this).attr('data-subtotalamount'));
    var totalamount = $(this).attr('data-totalamount');
    $('#TotalModal').text('Total ' + totalamount + ' Rs');
    $('#total').text(totalamount);
    $('#Paid').val($(this).attr('data-paidamount'));
    $('#ReturnChange span').text($(this).attr('data-balance'));
    $('#ItemsNum span,#ItemsNum2 span').text($(this).attr('data-totalitems'));
    $('.PurchaseTab').addClass('active in');
    $('.PurchaseDetailTab').removeClass('active in');
    Select2DropDownLoading();
    PurchaseDetail_PartialView(PurchaseID);
});

//*************************Purchase Payment Model*****************************//

function PurchasePaymentModel() {
    
    if ($('.PurchaseDetailRow').length > 0) {
        $.notify("Save the sale first!", { position: "top center", className: 'error' });
    }
    else {
        $('#AddPurchase').modal('show');
    }
}

//Open Purchase Payment Model From Purchase DetailGrid
function PurchaseDetailPaymentModel(id, totalamount, totalitems,PaidAmount) {
    if ($('.PurchaseDetailRow').length > 0) {
        $.notify("Save the sale first!", { position: "top center", className: 'error' });
    }
    else {
        $('#AddPurchase').modal('show');
        if ((id != null) || (id != "") || (id != undefined)) {
            $('#ReturnChange span').text('0');
            $('#Paid').val(PaidAmount);
            $('#txtPurchaseId').val(id);
            $('#total').text(totalamount);
            $('#TotalModal').text('Total ' + totalamount + ' Rs');
            $('#ItemsNum2 span').text(totalitems);
            CalculateTotal();
        }
    }
}

// ********************************* change calculations************************************/
$('#Paid').on('keyup', function () {
    var change = -(parseFloat($('#total').text()) - parseFloat($(this).val()));
    if (change < 0) {
        $('#ReturnChange span').text(change.toFixed(3));
        $('#ReturnChange span').addClass("red");
        $('#ReturnChange span').removeClass("light-blue");
    } else {
        $('#ReturnChange span').text(change.toFixed(3));
        $('#ReturnChange span').removeClass("red");
        $('#ReturnChange span').addClass("light-blue");
    }
});

//  **********************Calculate menu************************************/
function CalculateTotal() {
    var Total = 0.0;
    $('.NetTotal').each(function (index, element) {
        var NetTotal = $('.NetTotal').val();
        Total = parseFloat($(this).text()) + Total;
    });
    $('#Subtot').text(Total);
    total_change();
}

//********************************* function to calculate a percentage from a number************************************/
function percentage(tot, n) {
    var perc;
    perc = ((parseFloat(tot) * (parseFloat(n ? n : 0) * 0.01)));
    return perc;
}

//********************************* function to calculate the total number************************************/

function BonusCalculation(price, bonus, quantity) {
    var quan = quantity - bonus; //its convert 10 into 0.10
    var mult = price * quan; // gives the value for subtract from main value
    var discont = price - mult;
    return mult;
}

function total_change() {
    var tot;
    if (($('.TAX').val().indexOf('%') == -1) && ($('.Remise').val().indexOf('%') == -1)) {
        tot = parseFloat($('#Subtot').text().replace(/ /g, '')) + parseFloat($('.TAX').val() ? $('.TAX').val() : 0);
        $('#taxValue').text('Rs');
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(3) + ' Rs');
        tot = tot - parseFloat($('.Remise').val() ? $('.Remise').val() : 0);
    } else if (($('.TAX').val().indexOf('%') != -1) && ($('.Remise').val().indexOf('%') == -1)) {
        tot = parseFloat($('#Subtot').text()) + percentage($('#Subtot').text(), $('.TAX').val());
        $('#taxValue').text(percentage($('#Subtot').text(), $('.TAX').val()).toFixed(3) + ' Rs');
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(3) + ' Rs');
        tot = tot - parseFloat($('.Remise').val() ? $('.Remise').val() : 0);
    } else if (($('.TAX').val().indexOf('%') != -1) && ($('.Remise').val().indexOf('%') != -1)) {
        tot = parseFloat($('#Subtot').text()) + percentage($('#Subtot').text(), $('.TAX').val());
        $('#taxValue').text(percentage($('#Subtot').text(), $('.TAX').val()).toFixed(3) + ' Rs');
        tot = tot - percentage($('#Subtot').text(), $('.Remise').val());
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(3) + ' Rs');
    } else if (($('.TAX').val().indexOf('%') == -1) && ($('.Remise').val().indexOf('%') != -1)) {
        tot = parseFloat($('#Subtot').text()) + parseFloat($('.TAX').val() ? $('.TAX').val() : 0);
        tot = tot - percentage($('#Subtot').text(), $('.Remise').val());
        $('#taxValue').text('Rs');
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(3) + ' Rs');
    }
    $('#total').text(tot.toFixed(3));
    $('#TotalModal').text('Total ' + tot.toFixed(3) + ' Rs');
}



$(document).on('click', '.RemovePurchaseDetailRow', function (event) {
    var CurrentRow = $(this).closest("tr");
    //var CurrentRow = document.querySelector('.RemovePurchaseDetailRow').parentElement.parentElement.parentElement;
    var PurchaseDetailID = $(this).closest("tr").attr('data-purchasedetailid');
    var quantity = CurrentRow.find('td:eq(3)').text();
    var bonus = CurrentRow.find('td:eq(4)').text();
    var items = parseInt($('#ItemsNum span').text());
    if (CurrentRow.hasClass('PurchaseDetailRow') == true) {
        $(CurrentRow).remove();
        if (items > 0) {
            var inc = items - quantity;
        }
        else
            $('#ItemsNum span,#ItemsNum2 span').text("0");
        $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
        var rowCount = $('#TablePurchaseCart tbody tr').length;
        if (rowCount == 0) {
            $('#TablePurchaseCart tbody').append('<tr class="odd removerow"><td valign = "top" colspan = "7" class= "dataTables_empty"> No data available in table</td></tr>');
        }
        CalculateTotal();
    }
    else {
        swal({
            title: 'Are you sure ?',
            text: 'You will not be able to recover this Data later!',
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: 'Yes, delete it!',
            closeOnConfirm: false
        },
            function () {
                $.ajax({
                    url: "/ManagePurchase/CancelPurchaseDetailRow",
                    data: JSON.stringify({
                        PurchaseDetailID: PurchaseDetailID,
                    }),
                    type: "POST",
                    dataType: "json",
                    contentType: 'application/json; charset=utf-8'
                }).done(function (data) {
                    if (data.Success) {
                        $response = JSON.parse(data.Response);
                        if ($response.pFlag === "1") {
                            var PurchaseID = $('#txtPurchaseId').val();
                            PurchaseDetail_PartialView(PurchaseID);
                            if (items > 0) {
                                var inc = items - quantity;
                            }
                            else
                                $('#ItemsNum span,#ItemsNum2 span').text("0");
                            $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
                            swal($response.pFlag_Desc, 'the data has been clear.', "success");
                        }
                        else {
                            swal('ERROR!', 'An Internal Error', "danger");
                        }
                    }
                });
            });
    }
});

function DeletPurchase(PurchaseID) {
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
                url: "/ManagePurchase/DeleteRecord",
                data: JSON.stringify({
                    PurchaseID: PurchaseID
                }),
                type: "POST",
                dataType: "json",
                contentType: 'application/json; charset=utf-8'
            }).done(function (data) {
                if (data.Success == true) {
                    Sales_PartialView();
                    $response = JSON.parse(data.Response);
                    if ($response.pFlag == "1") {
                        swal('Deleted!', $response.pFlag_Desc, "success");
                    }
                    else {
                        swal('Failed!', $response.pFlag_Desc, "error");
                    }
                }
            });
        }
        else
            swal('Failed!', 'Incorrect Password', "error");
    })
};

//**************************************Clear************************************/

function Clear() {
    $('#TablePurchaseCart tbody tr').remove();
    $('#ddlsupplier').val('0').trigger('change');
    $('#txtPurchaseId').val("0");
    $('#Paid').val('0');
    $('#ReturnChange span').text('0');
    $('.Remise').val('0');
    $('.TAX').val('0%');
    $('#taxValue').text('0');
    $('#total').text('0');
    $('#TotalModal').text("");
    $('#Subtot').text('0.00');
    $('#ItemsNum span, #ItemsNum2 span').text("0");
    $('#TablePurchaseCart tbody').append('<tr class="odd removerow"><td valign = "top" colspan = "7" class= "dataTables_empty"> No data available in table</td></tr>');
}

function ClearProduct() {
    $('#ddlproduct').val('0').trigger('change');
    $('#txtquantity').val(null);
    $('#txtsaleprice').val(null);
    $('#txtpurchaseprice').val(null);
    $('#txtbonus').val(null);
}


function Select2DropDownLoading() {
    $('.js-select-options').select2({
        placeholder: 'Select an option'
    });
}
