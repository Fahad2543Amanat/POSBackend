const e={name:`Marwan Optical`,address:``,phone:`0327-5152248`,footerMessage:`Thank You for Choosing Us!`,footerSubMessage:`Quality Eyewear & Optics`,policyNotes:[`Fridge items & cutting strips cannot be returned`,`Return/exchange within 3 days only, with bill`,`Thank you for visiting us!`]},t=t=>{if(!t)return e;let n=t.termsAndConditions||``,r=n?n.split(`
`).filter(e=>e.trim()):e.policyNotes;return{name:t.storeName||e.name,address:t.storeAddress||e.address,phone:t.storePhone||e.phone,footerMessage:t.footerMessage||e.footerMessage,footerSubMessage:t.footerSubMessage||e.footerSubMessage,softwareCredit:t.softwareCredit||e.softwareCredit,softwareContact:t.softwareContact||e.softwareContact,policyNotes:r}},n=(t,n=e)=>{let{orderNumber:r,date:i,customerType:a,items:o=[],subtotal:s=0,flatDiscount:c=0,percentDiscountAmount:l=0,miscAdjustment:u=0,totalPayable:d=0,cashierName:f=`Admin`,roleName:p=`Admin`,paidAmount:m,changeReturned:h,changeLabel:g,remarks:_=`Regular Customer`,footerMessage:v,footerSubMessage:y,previousBalance:b=0,currentBalance:x=0}=t,S=(l||0)+(c||0),C=(e=>{let t=new Date(e);return isNaN(t.getTime())?new Date:t})(i),w=new Intl.DateTimeFormat(`en-GB`,{timeZone:`Asia/Karachi`,year:`numeric`,month:`2-digit`,day:`2-digit`}),T=new Intl.DateTimeFormat(`en-GB`,{timeZone:`Asia/Karachi`,hour:`2-digit`,minute:`2-digit`,second:`2-digit`,hour12:!1}),E=w.format(C).split(`/`).reverse().join(`-`),D=T.format(C),O=o.map(e=>{let t=e.price*e.qty-(e.discountAmount||0);return`
        <div style="display:flex; align-items:flex-start; margin-bottom:2px; font-size:11px; page-break-inside: avoid;">
          <span style="flex:1; line-height:1.4; padding-right: 4px;">${e.name}</span>
          <span style="width:35px; text-align:right; flex-shrink: 0;">${e.qty}</span>
          <span style="width:45px; text-align:right; flex-shrink: 0;">${Math.round(e.price)}</span>
          <span style="width:50px; text-align:right; flex-shrink: 0;">${Math.round(t)}</span>
        </div>
      `}).join(``);return`
<!DOCTYPE html>
<html>
<head>
  <meta charset="UTF-8" />
  <title>Receipt #${r}</title>
  <style>
    * { margin: 0; padding: 0; box-sizing: border-box; }
    @page { 
      size: 80mm auto; 
      margin: 0; 
    }
    html, body {
      width: 80mm;
      margin: 0 auto;
      padding: 0;
      font-family: Arial, Helvetica, sans-serif;
      font-size: 11px;
      color: #000;
      background: #fff;
    }
    #receipt-root { 
      width: 72mm; /* Standard printable area for 80mm paper */
      margin: 0 auto; 
      padding: 4mm 0;
    }
    
    .divider { border: none; border-top: 1px dashed #000000; margin: 12px 0; }
    .row { display: flex; justify-content: space-between; margin-bottom: 5px; font-size: 11px; }
    .secondary { color: #000000; }
    .bold { font-weight: 700; }
    
    .logo-circle {
      width: 44px; height: 44px; border-radius: 50%; background: #e8f0fe;
      display: flex; align-items: center; justify-content: center;
      margin: 0 auto 6px; font-size: 13px; font-weight: 500; color: #1a73e8;
      font-family: sans-serif;
    }
    
    @media print {
      html, body { width: 80mm; margin: 0 auto; padding: 0; }
      #receipt-root { width: 72mm; margin: 0 auto; border: none; padding: 0; }
    }
  </style>
</head>
<body>
  <div id="receipt-root">
    
    <p style="text-align: center; font-family: sans-serif; font-size: 20px; font-weight: 800; margin: 0 0 1px;">
      ${n.name||`Marwan Optical`}
    </p>
    
    <p style="text-align: center; font-size: 10px; color: #000; line-height: 1.6; margin: 0; white-space: pre-line; overflow-wrap: break-word; word-break: break-word;">
      ${n.phone||`0302-8759360`}
    </p>

    <hr class="divider" />

    <div class="row" style="font-size: 13px; margin-bottom: 8px;"><span class="secondary bold">Invoice No:</span><span class="bold">${r}</span></div>
    <div class="row"><span class="secondary">Date:</span><span>${E}</span></div>
    <div class="row"><span class="secondary">Time:</span><span>${D}</span></div>
    <div class="row"><span class="secondary">Customer:</span><span>${a||`Walking customer`}</span></div>
    <div class="row"><span class="secondary">Remark:</span><span>${_}</span></div>

    <hr class="divider" />

    <div style="display:flex; justify-content:space-between; margin-bottom:4px; font-size:11px; font-weight:700; border-bottom: 1px solid #000; padding-bottom: 4px; page-break-inside: avoid;">
      <span style="flex:1;">Item Name</span>
      <span style="width:35px; text-align:right;">Qty</span>
      <span style="width:45px; text-align:right;">Price</span>
      <span style="width:50px; text-align:right;">Total</span>
    </div>

    ${O}

    <hr class="divider" />

    <div class="row"><span>Total Items:</span><span>${o.length}</span></div>
    <div class="row"><span>Operator:</span><span class="bold">${String(f).replace(/^Emp:\s*/i,``)}</span></div>

    <div style="border-top: 1px solid #eee; padding-top: 6px;">
      <div class="row"><span>Gross Total:</span><span>Rs. ${Math.round(s||d+S)}</span></div>
      ${S>0?`
          <div class="row"><span>Flat Disc:</span><span>${Math.round(S)}</span></div>
          <div class="row" style="font-weight: 500;"><span>Net Total:</span><span>Rs. ${Math.round(d)}</span></div>
        `:``}
      ${m!=null&&Number(m)>0?`
          <hr class="divider" />
          <div class="row" style="font-weight: 500;"><span>Paid Amount:</span><span>Rs. ${Math.round(m).toLocaleString()}</span></div>
          ${h!=null&&Number(h)>0?`<div class="row" style="font-weight: 600; color: ${g===`Change`||g===`Return Change`?`#000000ff`:`#dc2626`};"><span>${g||`Change`}:</span><span>Rs. ${Math.round(h).toLocaleString()}</span></div>`:``}
        `:``}
    </div>

    ${b!=0||a&&a!==`Walking customer`?`
        <div style="border-top: 1px dashed #000; padding-top: 6px; margin-top: 6px;">
          <div style="text-align: center; font-weight: 700; margin-bottom: 5px; text-decoration: underline;">LEDGER SUMMARY</div>
          
          <div class="row">
            <span>Previous Ledger Balance</span>
            <span>${b<0?`(Credit: RS ${Math.abs(Math.round(b)).toLocaleString()})`:`(Debit: RS ${Math.round(b).toLocaleString()})`}</span>
          </div>

          <div class="row">
            <span>Grand Total</span>
            <span>RS ${Math.round(d).toLocaleString()}</span>
          </div>

          <div class="row" style="border-top: 1px dotted #000; margin-top: 2px; padding-top: 2px;">
            <span>Net Balance (Incl. Bill)</span>
            <span>${b+d<0?`(Credit: RS ${Math.abs(Math.round(b+d)).toLocaleString()})`:`(Debit: RS ${Math.round(b+d).toLocaleString()})`}</span>
          </div>

          <div class="row">
            <span>Paid Amount</span>
            <span>RS ${Math.round(m||0).toLocaleString()}</span>
          </div>

          <div class="row" style="font-weight: 800; border-top: 1px solid #000; margin-top: 4px; padding-top: 4px; font-size: 11px;">
            <span style="white-space: nowrap; margin-right: 4px;">Final Ledger Balance</span>
            <span style="text-align: right;">${x<0?`(Credit: RS ${Math.abs(Math.round(x)).toLocaleString()})`:`(Debit: RS ${Math.round(x).toLocaleString()})`}</span>
          </div>
        </div>
      `:``}

    <hr class="divider" />

    ${(n.policyNotes||[]).map(e=>`<p style="font-size: 10px; color: #000; margin: 3px 0;">⇒ ${e}</p>`).join(``)}

    <hr class="divider" />
    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-top: 4px;">
      <div style="text-align: left; font-size: 9px; font-weight: 600; color: #000; line-height: 1.3;">
        POS System developed<br/>by CodeSync Lab<br/>
        <span style="font-size: 8px; font-weight: 600; color: #000">Fahad: 0342-7111537</span><br/>
        <span style="font-size: 8px; font-weight: 600; color: #000">Abdullah: 0300-8323643</span>
      </div>
      <div style="text-align: right; font-size: 9px; font-weight: 600; color: #000; line-height: 1.3;">
        ${v||`Thank You for Choosing Us!`}<br/>
        <span style="font-size: 8px; color: #000; font-weight: 600;">${y||``}</span>
      </div>
    </div>
  </div>
</body>
</html>
`};export{t as n,n as r,e as t};