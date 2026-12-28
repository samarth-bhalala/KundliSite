(() => {
    const translations = {
        "Home": "\u0AB9\u0ACB\u0AAE",
        "Other Services": "\u0A85\u0AA8\u0ACD\u0AAF \u0AB8\u0AC7\u0AB5\u0ABE\u0A93",
        "About Us": "\u0A85\u0AAE\u0ABE\u0AB0\u0ABE \u0AB5\u0ABF\u0AB6\u0AC7",
        "Contact Us": "\u0AB8\u0A82\u0AAA\u0AB0\u0ACD\u0A95 \u0A95\u0AB0\u0ACB",
        "My Orders": "\u0AAE\u0ABE\u0AB0\u0ABE \u0A93\u0AB0\u0ACD\u0AA1\u0AB0",
        "Admin": "\u0A8F\u0AA1\u0AAE\u0ABF\u0AA8",
        "Login": "\u0AAA\u0ACD\u0AB0\u0AB5\u0AC7\u0AB6",
        "Register": "\u0AA8\u0ACB\u0A82\u0AA7\u0AA3\u0AC0",
        "Logout": "\u0AAC\u0AB9\u0ABE\u0AB0 \u0AA8\u0AC0\u0A95\u0AB3\u0ACB",
        "Hello": "\u0AA8\u0AAE\u0AB8\u0ACD\u0AA4\u0AC7",
        "Order Your Kundli": "\u0AA4\u0AAE\u0ABE\u0AB0\u0AC0 \u0A95\u0AC1\u0A82\u0AA1\u0AB3\u0AC0 \u0AAC\u0AA8\u0ABE\u0AB5\u0ACB",
        "Choose a package": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0AAA\u0AB8\u0A82\u0AA6 \u0A95\u0AB0\u0ACB",
        "No packages are currently available.": "\u0AB9\u0ABE\u0AB2\u0AAE\u0ABE\u0A82 \u0A95\u0ACB\u0A88 \u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0A89\u0AAA\u0AB2\u0AAC\u0ACD\u0AA7 \u0AA8\u0AA5\u0AC0.",
        "Birth details": "\u0A9C\u0AA8\u0ACD\u0AAE\u0AA8\u0AC0 \u0AB5\u0ABF\u0A97\u0AA4\u0ACB",
        "Name": "\u0AA8\u0ABE\u0AAE",
        "Gender": "\u0AB2\u0ABF\u0A82\u0A97",
        "Select gender": "\u0AB2\u0ABF\u0A82\u0A97 \u0AAA\u0AB8\u0A82\u0AA6 \u0A95\u0AB0\u0ACB",
        "Male": "\u0AAA\u0AC1\u0AB0\u0AC1\u0AB7",
        "Female": "\u0AB8\u0ACD\u0AA4\u0ACD\u0AB0\u0AC0",
        "Other": "\u0A85\u0AA8\u0ACD\u0AAF",
        "Date of birth": "\u0A9C\u0AA8\u0ACD\u0AAE \u0AA4\u0ABE\u0AB0\u0AC0\u0A96",
        "Time of birth": "\u0A9C\u0AA8\u0ACD\u0AAE \u0AB8\u0AAE\u0AAF",
        "City": "\u0AB6\u0AB9\u0AC7\u0AB0",
        "State": "\u0AB0\u0ABE\u0A9C\u0ACD\u0AAF",
        "Country": "\u0AA6\u0AC7\u0AB6",
        "Phone": "\u0AAB\u0ACB\u0AA8",
        "Email": "\u0A88\u0AAE\u0AC7\u0A87\u0AB2",
        "Continue": "\u0A86\u0A97\u0AB3 \u0AB5\u0AA7\u0ACB",
        "All services, one helpful place": "\u0AAC\u0AA7\u0AC0 \u0AB8\u0AC7\u0AB5\u0ABE\u0A93, \u0A8F\u0A95 \u0A9C \u0AB8\u0AB9\u0ABE\u0AAF\u0A95 \u0AB8\u0ACD\u0AA5\u0AB3",
        "Reliable help with online forms, certificates, printing and more.": "\u0A93\u0AA8\u0AB2\u0ABE\u0A87\u0AA8 \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE, \u0AAA\u0ACD\u0AB0\u0AAE\u0ABE\u0AA3\u0AAA\u0AA4\u0ACD\u0AB0, \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F\u0ABF\u0A82\u0A97 \u0A85\u0AA8\u0AC7 \u0AB5\u0AA7\u0AC1 \u0AAE\u0ABE\u0A9F\u0AC7 \u0AB5\u0ABF\u0AB6\u0ACD\u0AB5\u0AB8\u0AA8\u0AC0\u0AAF \u0AB8\u0AB9\u0ABE\u0AAF.",
        "Government exam forms": "\u0AB8\u0AB0\u0A95\u0ABE\u0AB0\u0AC0 \u0AAA\u0AB0\u0AC0\u0A95\u0ACD\u0AB7\u0ABE \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE",
        "Government scheme applications": "\u0AB8\u0AB0\u0A95\u0ABE\u0AB0\u0AC0 \u0AAF\u0ACB\u0A9C\u0AA8\u0ABE\u0A93\u0AA8\u0ABE \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE",
        "Computerized birth Kundli": "\u0A95\u0AAE\u0ACD\u0AAA\u0ACD\u0AAF\u0AC1\u0A9F\u0AB0\u0ABE\u0A87\u0A9D\u0ACD\u0AA1 \u0A9C\u0AA8\u0ACD\u0AAE\u0A95\u0AC1\u0A82\u0AA1\u0AB3\u0AC0",
        "Color Xerox and CMYK printing": "\u0A95\u0AB2\u0AB0 \u0A9D\u0AC7\u0AB0\u0ACB\u0A95\u0ACD\u0AB8 \u0A85\u0AA8\u0AC7 CMYK \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F\u0ABF\u0A82\u0A97",
        "Aadhaar, PAN and Ayushman card prints": "\u0A86\u0AA7\u0ABE\u0AB0, PAN \u0A85\u0AA8\u0AC7 \u0A86\u0AAF\u0AC1\u0AB7\u0ACD\u0AAE\u0ABE\u0AA8 \u0A95\u0ABE\u0AB0\u0ACD\u0AA1 \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F",
        "Online income certificate": "\u0A93\u0AA8\u0AB2\u0ABE\u0A87\u0AA8 \u0A86\u0AB5\u0A95\u0AA8\u0ACB \u0AA6\u0ABE\u0A96\u0AB2\u0ACB",
        "Marriage registration": "\u0AB2\u0A97\u0ACD\u0AA8 \u0AA8\u0ACB\u0A82\u0AA7\u0AA3\u0AC0",
        "MKBU admission and exam forms": "MKBU \u0AAA\u0ACD\u0AB0\u0AB5\u0AC7\u0AB6 \u0A85\u0AA8\u0AC7 \u0AAA\u0AB0\u0AC0\u0A95\u0ACD\u0AB7\u0ABE \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE",
        "Udyam registration": "\u0A89\u0AA6\u0ACD\u0AAF\u0AAE \u0AB0\u0A9C\u0ABF\u0AB8\u0ACD\u0A9F\u0ACD\u0AB0\u0AC7\u0AB6\u0AA8",
        "Kunvarbai Mameru application": "\u0A95\u0AC1\u0A82\u0AB5\u0AB0\u0AAC\u0ABE\u0A88 \u0AAE\u0ABE\u0AAE\u0AC7\u0AB0\u0AC1\u0A82 \u0AAF\u0ACB\u0A9C\u0AA8\u0ABE \u0A85\u0AB0\u0A9C\u0AC0",
        "Police clearance for employment": "\u0AA8\u0ACB\u0A95\u0AB0\u0AC0 \u0AAE\u0ABE\u0A9F\u0AC7 \u0AAA\u0ACB\u0AB2\u0ABF\u0AB8 \u0AA6\u0ABE\u0A96\u0AB2\u0ACB",
        "Driving licence applications": "\u0AA1\u0ACD\u0AB0\u0ABE\u0A87\u0AB5\u0ABF\u0A82\u0A97 \u0AB2\u0ABE\u0A87\u0AB8\u0AA8\u0ACD\u0AB8 \u0A85\u0AB0\u0A9C\u0AC0",
        "Disability certificate": "\u0AA6\u0ABF\u0AB5\u0ACD\u0AAF\u0ABE\u0A82\u0A97 \u0AAA\u0ACD\u0AB0\u0AAE\u0ABE\u0AA3\u0AAA\u0AA4\u0ACD\u0AB0",
        "Divyang bus pass": "\u0AA6\u0ABF\u0AB5\u0ACD\u0AAF\u0ABE\u0A82\u0A97 \u0AAC\u0AB8 \u0AAA\u0ABE\u0AB8",
        "Divyang railway forms": "\u0AA6\u0ABF\u0AB5\u0ACD\u0AAF\u0ABE\u0A82\u0A97 \u0AB0\u0AC7\u0AB2\u0AB5\u0AC7 \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE",
        "Disability pension application": "\u0AA6\u0ABF\u0AB5\u0ACD\u0AAF\u0ABE\u0A82\u0A97 \u0AAA\u0AC7\u0AA8\u0ACD\u0AB6\u0AA8 \u0A85\u0AB0\u0A9C\u0AC0",
        "7/12 and 8-A land records": "7/12 \u0A85\u0AA8\u0AC7 8-A \u0A9C\u0AAE\u0AC0\u0AA8\u0AA8\u0ABE \u0A89\u0AA4\u0ABE\u0AB0\u0ABE",
        "Property card printing": "\u0AAA\u0ACD\u0AB0\u0ACB\u0AAA\u0AB0\u0ACD\u0A9F\u0AC0 \u0A95\u0ABE\u0AB0\u0ACD\u0AA1 \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F",
        "Passport application forms": "\u0AAA\u0ABE\u0AB8\u0AAA\u0ACB\u0AB0\u0ACD\u0A9F \u0A85\u0AB0\u0A9C\u0AC0 \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE",
        "Passport-size photo printing": "\u0AAA\u0ABE\u0AB8\u0AAA\u0ACB\u0AB0\u0ACD\u0A9F \u0AB8\u0ABE\u0A87\u0A9D \u0AAB\u0ACB\u0A9F\u0ACB \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F",
        "Paper lamination": "\u0AAA\u0AC7\u0AAA\u0AB0 \u0AB2\u0AC7\u0AAE\u0ABF\u0AA8\u0AC7\u0AB6\u0AA8",
        "Document printing and copies": "\u0AA6\u0AB8\u0ACD\u0AA4\u0ABE\u0AB5\u0AC7\u0A9C \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F \u0A85\u0AA8\u0AC7 \u0AA8\u0A95\u0AB2",
        "About Bhalala Traders": "Bhalala Traders \u0AB5\u0ABF\u0AB6\u0AC7",
        "Helpful services, closer to you": "\u0AA4\u0AAE\u0ABE\u0AB0\u0AC0 \u0AA8\u0A9C\u0AC0\u0A95 \u0AB5\u0ABF\u0AB6\u0ACD\u0AB5\u0AB8\u0AA8\u0AC0\u0AAF \u0AB8\u0AC7\u0AB5\u0ABE\u0A93",
        "Birth details, thoughtfully presented": "\u0A9C\u0AA8\u0ACD\u0AAE\u0AA8\u0AC0 \u0AB5\u0ABF\u0A97\u0AA4\u0ACB, \u0AB8\u0AB0\u0AB3 \u0AB0\u0AC0\u0AA4\u0AC7",
        "Secure checkout": "\u0AB8\u0AC1\u0AB0\u0A95\u0ACD\u0AB7\u0ABF\u0AA4 \u0A9A\u0AC2\u0A95\u0AB5\u0AA3\u0AC0",
        "Pay securely": "\u0AB8\u0AC1\u0AB0\u0A95\u0ACD\u0AB7\u0ABF\u0AA4 \u0AB0\u0AC0\u0AA4\u0AC7 \u0A9A\u0AC2\u0A95\u0AB5\u0ACB",
        "Cancel": "\u0AB0\u0AA6 \u0A95\u0AB0\u0ACB",
        "Administration": "\u0AB5\u0AB9\u0ABF\u0AB5\u0A9F",
        "Dashboard": "\u0AA1\u0AC7\u0AB6\u0AAC\u0ACB\u0AB0\u0ACD\u0AA1",
        "Orders": "\u0A93\u0AB0\u0ACD\u0AA1\u0AB0",
        "Packages": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C\u0ACB",
        "Paid orders": "\u0A9A\u0AC2\u0A95\u0AB5\u0AC7\u0AB2\u0ABE \u0A93\u0AB0\u0ACD\u0AA1\u0AB0",
        "Orders today": "\u0A86\u0A9C\u0AA8\u0ABE \u0A93\u0AB0\u0ACD\u0AA1\u0AB0",
        "Total income": "\u0A95\u0AC1\u0AB2 \u0A86\u0AB5\u0A95",
        "Pending PDFs": "\u0AAC\u0ABE\u0A95\u0AC0 PDF",
        "Web Push notifications": "\u0AB5\u0AC7\u0AAC \u0AAA\u0AC1\u0AB6 \u0AB8\u0AC2\u0A9A\u0AA8\u0ABE\u0A93",
        "Enable notifications": "\u0AB8\u0AC2\u0A9A\u0AA8\u0ABE\u0A93 \u0A9A\u0ABE\u0AB2\u0AC1 \u0A95\u0AB0\u0ACB",
        "VAPID public key is not configured.": "VAPID \u0AAA\u0AAC\u0ACD\u0AB2\u0ABF\u0A95 \u0A95\u0AC0 \u0A97\u0ACB\u0AA0\u0AB5\u0AC7\u0AB2\u0AC0 \u0AA8\u0AA5\u0AC0.",
        "Manage Orders": "\u0A93\u0AB0\u0ACD\u0AA1\u0AB0 \u0AAE\u0AC7\u0AA8\u0AC7\u0A9C \u0A95\u0AB0\u0ACB",
        "Search": "\u0AB6\u0ACB\u0AA7\u0ACB",
        "Filter": "\u0AAB\u0ABF\u0AB2\u0ACD\u0A9F\u0AB0",
        "Clear": "\u0AB8\u0ABE\u0AAB \u0A95\u0AB0\u0ACB",
        "Customer": "\u0A97\u0ACD\u0AB0\u0ABE\u0AB9\u0A95",
        "Details": "\u0AB5\u0ABF\u0A97\u0AA4\u0ACB",
        "Previous": "\u0AAA\u0ABE\u0A9B\u0AB3",
        "Next": "\u0A86\u0A97\u0AB3",
        "Manage Packages": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0AAE\u0AC7\u0AA8\u0AC7\u0A9C \u0A95\u0AB0\u0ACB",
        "Add package": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0A89\u0AAE\u0AC7\u0AB0\u0ACB",
        "Description": "\u0AB5\u0AB0\u0ACD\u0AA3\u0AA8",
        "Price": "\u0A95\u0ABF\u0A82\u0AAE\u0AA4",
        "Active": "\u0AB8\u0A95\u0ACD\u0AB0\u0ABF\u0AAF",
        "Inactive": "\u0AA8\u0ABF\u0AB7\u0ACD\u0A95\u0ACD\u0AB0\u0ABF\u0AAF",
        "Edit": "\u0AAB\u0AC7\u0AB0\u0AAB\u0ABE\u0AB0 \u0A95\u0AB0\u0ACB",
        "Deactivate": "\u0AA8\u0ABF\u0AB7\u0ACD\u0A95\u0ACD\u0AB0\u0ABF\u0AAF \u0A95\u0AB0\u0ACB",
        "Save package": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0AB8\u0ABE\u0A9A\u0AB5\u0ACB",
        "Save changes": "\u0AAB\u0AC7\u0AB0\u0AAB\u0ABE\u0AB0 \u0AB8\u0ABE\u0A9A\u0AB5\u0ACB",
        "Privacy": "\u0A97\u0ACB\u0AAA\u0AA8\u0AC0\u0AAF\u0AA4\u0ABE",
        "Terms": "\u0AA8\u0ABF\u0AAF\u0AAE\u0ACB",
        "Refund policy": "\u0AB0\u0AC0\u0AAB\u0A82\u0AA1 \u0AA8\u0AC0\u0AA4\u0ABF",
        "Password": "\u0AAA\u0ABE\u0AB8\u0AB5\u0AB0\u0ACD\u0AA1",
        "Remember me": "\u0AAE\u0AA8\u0AC7 \u0AAF\u0ABE\u0AA6 \u0AB0\u0ABE\u0A96\u0ACB",
        "Send message": "\u0AB8\u0A82\u0AA6\u0AC7\u0AB6 \u0AAE\u0ACB\u0A95\u0AB2\u0ACB",
        "Subject": "\u0AB5\u0ABF\u0AB7\u0AAF",
        "Message": "\u0AB8\u0A82\u0AA6\u0AC7\u0AB6",
        "Other services": "\u0A85\u0AA8\u0ACD\u0AAF \u0AB8\u0AC7\u0AB5\u0ABE\u0A93",
        "Helpful services, closer to you": "\u0AA4\u0AAE\u0ABE\u0AB0\u0AC0 \u0AA8\u0A9C\u0AC0\u0A95 \u0AB5\u0ABF\u0AB6\u0ACD\u0AB5\u0AB8\u0AA8\u0AC0\u0AAF \u0AB8\u0AC7\u0AB5\u0ABE\u0A93",
        "All services, one helpful place": "\u0AAC\u0AA7\u0AC0 \u0AB8\u0AC7\u0AB5\u0ABE\u0A93, \u0A8F\u0A95 \u0A9C \u0AB8\u0AB9\u0ABE\u0AAF\u0A95 \u0AB8\u0ACD\u0AA5\u0AB3",
        "Reliable help with online forms, certificates, printing and more.": "\u0A93\u0AA8\u0AB2\u0ABE\u0A87\u0AA8 \u0AAB\u0ACB\u0AB0\u0ACD\u0AAE, \u0AAA\u0ACD\u0AB0\u0AAE\u0ABE\u0AA3\u0AAA\u0AA4\u0ACD\u0AB0 \u0A85\u0AA8\u0AC7 \u0AAA\u0ACD\u0AB0\u0ABF\u0AA8\u0ACD\u0A9F\u0ABF\u0A82\u0A97 \u0AAE\u0ABE\u0A9F\u0AC7 \u0AB8\u0AB9\u0ABE\u0AAF",
        "Need help with a service?": "\u0A95\u0ACB\u0A88 \u0AB8\u0AC7\u0AB5\u0ABE\u0AAE\u0ABE\u0A82 \u0AAE\u0AA6\u0AA6 \u0A9C\u0ACB\u0A88\u0A8F \u0A9B\u0AC7?",
        "Need help with an order?": "\u0A93\u0AB0\u0ACD\u0AA1\u0AB0\u0AAE\u0ABE\u0A82 \u0AAE\u0AA6\u0AA6 \u0A9C\u0ACB\u0A88\u0A8F \u0A9B\u0AC7?",
        "Completed": "\u0AAA\u0AC2\u0AB0\u0ACD\u0AA3",
        "Paid": "\u0A9A\u0AC2\u0A95\u0AB5\u0AC7\u0AB2",
        "Pending": "\u0AAC\u0ABE\u0A95\u0AC0",
        "Amount": "\u0AB0\u0A95\u0AAE",
        "Status": "\u0AB8\u0ACD\u0AA5\u0ABF\u0AA4\u0ABF",
        "Date": "\u0AA4\u0ABE\u0AB0\u0AC0\u0A96",
        "Pay now": "\u0AB9\u0AB5\u0AC7 \u0A9A\u0AC2\u0A95\u0AB5\u0ACB",
        "Download PDF": "PDF \u0AA1\u0ABE\u0A89\u0AA8\u0AB2\u0ACB\u0AA1 \u0A95\u0AB0\u0ACB",
        "Save pending order": "\u0AAC\u0ABE\u0A95\u0AC0 \u0A93\u0AB0\u0ACD\u0AA1\u0AB0 \u0AB8\u0ABE\u0A9A\u0AB5\u0ACB",
        "Start over": "\u0AAB\u0AB0\u0AC0\u0AA5\u0AC0 \u0AB6\u0AB0\u0AC2 \u0A95\u0AB0\u0ACB",
        "Cancel": "\u0AB0\u0AA6 \u0A95\u0AB0\u0ACB",
        "Add package": "\u0AAA\u0AC7\u0A95\u0AC7\u0A9C \u0A89\u0AAE\u0AC7\u0AB0\u0ACB",
        "Enable notifications for paid Kundli orders on this device.": "\u0A86 \u0AA1\u0ABF\u0AB5\u0ABE\u0A87\u0AB8 \u0AAA\u0AB0 \u0A9A\u0AC2\u0A95\u0AB5\u0AC7\u0AB2\u0ABE \u0A93\u0AB0\u0ACD\u0AA1\u0AB0\u0AA8\u0AC0 \u0AB8\u0AC2\u0A9A\u0AA8\u0ABE\u0A93 \u0A9A\u0ABE\u0AB2\u0AC1 \u0A95\u0AB0\u0ACB."
    };

    const originalText = new WeakMap();
    const getLanguage = () => {
        try { return localStorage.getItem("bhalala-language") === "gu" ? "gu" : "en"; }
        catch { return "en"; }
    };

    function applyLanguage() {
        const language = getLanguage();
        document.documentElement.lang = language;
        document.documentElement.classList.toggle("language-gujarati", language === "gu");
        const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
        let node;
        while ((node = walker.nextNode())) {
            if (node.parentElement?.closest("script,style,textarea")) continue;
            const source = originalText.get(node) ?? node.nodeValue;
            originalText.set(node, source);
            const key = source.trim().replace(/\s+/g, " ");
            const translated = language === "gu" ? translations[key] : source.trim();
            if (translated) {
                const leading = source.match(/^\s*/)?.[0] ?? "";
                const trailing = source.match(/\s*$/)?.[0] ?? "";
                node.nodeValue = `${leading}${translated}${trailing}`;
            }
        }
        const toggle = document.getElementById("languageToggle");
        if (toggle) toggle.textContent = language === "gu" ? "EN" : "\u0A97\u0AC1\u0A9C\u0AB0\u0ABE\u0AA4\u0AC0";
    }

    document.addEventListener("DOMContentLoaded", () => {
        applyLanguage();
        document.getElementById("languageToggle")?.addEventListener("click", () => {
            try { localStorage.setItem("bhalala-language", getLanguage() === "gu" ? "en" : "gu"); }
            catch { document.documentElement.lang = "en"; }
            applyLanguage();
        });
    });
})();
