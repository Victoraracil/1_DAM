package com.dam.main;

import com.dam.entities.Invoice;
import com.dam.entities.InvoiceFactory;
import com.dam.entities.InvoiceType;

public class Main
{
    public static void main(String[]args){

        Invoice myInvoice = InvoiceFactory.getInvoice(InvoiceType.NORMAL);
        Invoice myInvoiceRed = InvoiceFactory.getInvoice(InvoiceType.REDUCED);

        myInvoice.setId(1);
        myInvoice.setAmount(1000);

        myInvoiceRed.setId(2);
        myInvoiceRed.setAmount(500);

        System.out.println(myInvoice.getAmountVAT());
        System.out.println(myInvoiceRed.getAmountVAT());
    }
}

