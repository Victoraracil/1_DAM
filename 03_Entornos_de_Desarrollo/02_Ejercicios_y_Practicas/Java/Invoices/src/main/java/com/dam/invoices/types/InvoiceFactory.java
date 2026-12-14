package com.dam.invoices.types;

import static com.dam.invoices.types.InvoiceCounter.myCounter;

public class InvoiceFactory
{
    public static Invoice getInvoice(InvoiceType type)
    {
        if (type == InvoiceType.NORMAL){
            myCounter.increaseCounter();
            return new InvoiceVAT();

        } else if (type == InvoiceType.REDUCED) {
            myCounter.increaseCounter();
            return new InvoiceVATReduced();

        }else if (type == InvoiceType.SUPERREDUCED){
            myCounter.increaseCounter();
            return new InvoiceSuperReducedVAT();

        } else {
            return null;
        }
    }
}

