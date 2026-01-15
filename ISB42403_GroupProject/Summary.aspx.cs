using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class Summary : System.Web.UI.Page
    {
        private const decimal TaxRate = 0.07m; // 7% tax
        private const decimal ServiceFee = 5.00m; // Fixed service fee

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Display logged-in user
                lblUsername.Text = Session["Username"]?.ToString() ?? "Guest";

                // Bind cart items
                BindCart();

                // Calculate totals
                CalculateTotal();
            }
        }

        private void BindCart()
        {
            if (Session["Cart"] != null)
            {
                var cart = (List<Products.Product>)Session["Cart"];
                OrderRepeater.DataSource = cart;
                OrderRepeater.DataBind();
            }
        }

        private void CalculateTotal()
        {
            decimal subtotal = 0;
            if (Session["Cart"] != null)
            {
                var cart = (List<Products.Product>)Session["Cart"];
                subtotal = cart.Sum(p => p.Price * p.Quantity);
            }

            decimal tax = subtotal * TaxRate;
            decimal totalBeforePromo = subtotal + tax + ServiceFee;

            // Apply promo code if entered
            decimal discount = 0;
            if (!string.IsNullOrEmpty(txtPromo.Text.Trim()))
            {
                discount = CalculatePromoDiscount(txtPromo.Text.Trim().ToUpper(), totalBeforePromo);
            }

            decimal total = totalBeforePromo - discount;

            // Update labels
            lblSubtotal.Text = subtotal.ToString("0.00");
            lblTax.Text = tax.ToString("0.00");
            lblServiceFee.Text = ServiceFee.ToString("0.00");
            lblDiscount.Text = discount.ToString("0.00");
            lblTotal.Text = total.ToString("0.00");
        }

        private decimal CalculatePromoDiscount(string promoCode, decimal total)
        {
            // Sample promo codes
            var promos = new Dictionary<string, decimal>
            {
                { "GAMER10", 0.10m },      // 10% off
                { "NEWPLAYER5", 0.05m },   // 5% off
            };

            if (promos.ContainsKey(promoCode))
            {
                decimal discount;
                if (promos[promoCode] < 1) // percentage discount
                    discount = total * promos[promoCode];
                else // fixed RM discount
                    discount = promos[promoCode];

                lblPromoMessage.Text = $"Promo code applied: {promoCode}";
                lblPromoMessage.ForeColor = System.Drawing.Color.LightGreen;
                return discount;
            }

            lblPromoMessage.Text = "Invalid promo code";
            lblPromoMessage.ForeColor = System.Drawing.Color.Red;
            return 0;
        }

        protected void btnApplyPromo_Click(object sender, EventArgs e)
        {
            // Recalculate totals with promo code
            CalculateTotal();
        }

        protected void btnProceedToPayment_Click(object sender, EventArgs e)
        {
            // Save selected payment method
            Session["PaymentMethod"] = rblPayment.SelectedValue ?? "Card";

            // Save promo code
            Session["PromoCode"] = txtPromo.Text.Trim();

            // Save total after promo
            Session["TotalAfterPromo"] = decimal.Parse(lblTotal.Text);

            Response.Redirect("Payment.aspx");
        }
    }
}
