/*
 Calculations Clarifications:

=> Price  = ConsumerPrice * (100/114)  =>  [If NoVat = false]
=> Price = ConsumerPrice               =>  [If NoVat =true]

 1-TotalValue = Quantity * Price
 2-DiscountValue = TotalValue * (Discount /100)
 3-AddedDiscountValue = (TotalValue - DiscountValue) * (AddedDiscount /100)    =>      [If AddedDiscount >= 0 && AddedDiscount <=100]
                      = TotalValue * (AddedDiscount /100)                      =>      [If AddedDiscount < 0]
 4-TotalPrice = TotalValue - (DiscountValue + AddedDiscountValue)

 5-VatValue = (((BonusQty + Quantity) * Price) - (DiscountValue - AddedDiscountValue)) * (14/100)   => [If NoVat = false]
            = 0                                                                                     => [If NoVat = true]

 6-NetValue = TotalPrice + VatValue

 */


class CalculateTransactions {

    constructor(Quantity, ConsumerPrice, BonusQty, NoVat, MainDiscount, AddedDiscount, EditTotalPrice, POqty, IsO) {
        this.Quantity = Quantity || 0;
        this.ConsumerPrice = ConsumerPrice || 0;
        this.BonusQty = BonusQty || 0;
        this.NoVat = NoVat || false;
        this.MainDiscount = MainDiscount || 0;
        this.AddedDiscount = AddedDiscount || 0;
        this.EditTotalPrice = EditTotalPrice || 0;
        this.POqty = POqty || 0;
        this.IsO = IsO || false;
    }

    GetCalculations(Quantity, ConsumerPrice, BonusQty, NoVat, MainDiscount, AddedDiscount, EditTotalPrice, POqty, IsO) {
        //  debugger;
        let ReturnedObject = {
            Price: 0,
            TotalValue: 0,
            DiscountValue: 0,
            AddedDiscountValue: 0,
            TotalPrice: 0,
            VatValue: 0,
            NetValue: 0,
            NoVat: false,
            EditTotalPrice: 0,
            BonusQty: 0
        };

        //    debugger;
        //if (IsReturn && OrigrinalBonus > 0) {
        //    let Bounce = OrigrinalBonus / OriginalQuantity * 100;
        //    BonusQty = Quantity - (Quantity * (100 / (100 + Bounce)));
        //    Quantity = (Quantity * (100 / (100 + Bounce)));
        //}
        //if (NoVat == false)
        //    ReturnedObject.Price = ConsumerPrice * (100 / 114);

        ReturnedObject.Price = ConsumerPrice;


        //1- Calculate TotalValue
        ReturnedObject.TotalValue = Math.round(Quantity * ReturnedObject.Price * 100) / 100;


        //2- Calculate DiscountValue
        if (IsO) {
            ReturnedObject.DiscountValue = Math.round(ReturnedObject.TotalValue * (MainDiscount / 100) * 100) / 100;

        } else {
            ReturnedObject.DiscountValue = roundNumber(MainDiscount / POqty * Quantity, 2);

        }


        //3- Calculate AddedDiscountValue
        if (IsO) {
            if (AddedDiscount < 0)
                ReturnedObject.AddedDiscountValue =
                    Math.round((ReturnedObject.TotalValue) * (AddedDiscount / 100) * 100) / 100;
            else
                ReturnedObject.AddedDiscountValue =
                    Math.round((ReturnedObject.TotalValue - ReturnedObject.DiscountValue) *
                        (AddedDiscount / 100) *
                        100) /
                    100;
        } else {
            ReturnedObject.AddedDiscountValue = roundNumber(AddedDiscount / POqty * Quantity, 2);

        }
        //4-Calculate TotalPrice

        ReturnedObject.TotalPrice = Math.round((ReturnedObject.TotalValue - (ReturnedObject.DiscountValue + ReturnedObject.AddedDiscountValue)) * 100) / 100;


        //5-Calculate VatValue
        if (NoVat == false || NoVat == null)
            ReturnedObject.VatValue = Math.round(ReturnedObject.TotalPrice * 0.14 * 100) / 100;

        else
            ReturnedObject.VatValue = 0;




        //6-Calculate NetValue
        ReturnedObject.NetValue = Math.round((ReturnedObject.TotalPrice + ReturnedObject.VatValue) * 100) / 100;

        return ReturnedObject;
    }



}


function GetTransactionValue(mainValue, mainQuantity, quantity) {
    return roundNumber((mainValue / mainQuantity) * quantity, 2);
    //Ex:  NetValue StockIn = (PO NetValue / PO Quantity) * StockIn Quantity
}

function roundNumber(num, dec) {
    var result = Math.round(num * Math.pow(10, dec)) / Math.pow(10, dec);
    return result;
}