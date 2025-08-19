document.addEventListener("DOMContentLoaded", function () {
    const a = document.querySelector("form[method='post'][action='/Home/ResetPassword']");
    console.log("Form element found:", a); // Debugging form element
    if (!a) {
        console.warn("No form element found with the specified selector.");
        return;
    }

    const b = document.querySelector("#password");
    const b1 = document.querySelector("#confirmpassword");
    console.log("Password input element found:", b); // Debugging password input
    if (!b) {
        console.warn("No password input element found with the specified ID.");
        return;
    }

    const c = {
        "alg": "RSA-OAEP-256",
        "e": "AQAB",
        "ext": true,
        "key_ops": ["encrypt"],
        "kty": "RSA",
        "n": "mpYvFKuixQi78PtHwGMe5pFbX6QWFBVN8unotmEekWfV89_VqNgjKYwWoIyXO3O2zxIxqJU7bswj8lIT4pw3tD0fdl7Dn6v1g99ZljwyYnnV4eAGtJNriG1r0L3dW_VV-b_hELF-giNGIBrK5dZF821jZUCj5f9EF3k4iDRWnwLGx4vhbeaQrRw-w24W8Ai6LawtV4ImZbCdRQQwXHxyYzhcp-yn5JroMN87i_7vPaFTzSs9mVdHFO__3YFyJ6SXq1SN2TdSBXb5Jd2tkSGGCiBNLHg-48jfaZxeDqdJfAZxBUdaS_ZJ4WI2VXpHFgCvX0VyCqAkpUsE6xD3Mbw-xw"
    };
    console.log("Key object:", c); // Debugging key object

    async function d(value) {
        try {
            console.log("Starting encryption process...");
            const e = await window.crypto.subtle.importKey(
                "jwk",
                c,
                { name: "RSA-OAEP", hash: "SHA-256" },
                true,
                ["encrypt"]
            );
            console.log("Key imported successfully:", e);

            const f = new TextEncoder().encode(value);
            console.log("Encoded password value:", f);

            const g = await window.crypto.subtle.encrypt(
                { name: "RSA-OAEP" },
                e,
                f
            );
            console.log("Encrypted data:", g);

            const encryptedValue = btoa(String.fromCharCode(...new Uint8Array(g)));
            console.log("Base64-encoded encrypted value:", encryptedValue);

            return encryptedValue;
        } catch (error) {
            console.error("Error during encryption:", error);
            throw error;
        }
    }

    a.addEventListener("submit", async function (h) {
        h.preventDefault();
        console.log("Form submission intercepted.");
        try {
            const i = await d(b.value);
            console.log("Encryption successful, updating password field.");
            b.value = i;

            const i1 = await d(b1.value);
            console.log("Encryption successful, updating password field.");
            b1.value = i1;

            a.submit();
        } catch (j) {
            console.error("Form submission failed due to encryption error:", j);
        }
    });
});

document.addEventListener("DOMContentLoaded", function () {

    const form = document.querySelector("form[method='post'][action='/']");
    console.log("Form element found:", form); // Debugging form element
    if (!form) {
        console.warn("No form element found with the specified selector.");
        return;
    }

    const a = document.querySelector(".login-button");
    console.log("Login button element found:", a);
    if (!a) {
        console.warn("No login button element found with the specified selector.");
        return;
    }

    const b = document.querySelector("#password");
    console.log("Password input element found:", b); // Debugging password input
    if (!b) {
        console.warn("No password input element found with the specified ID.");
        return;
    }

    const c = {
        "alg": "RSA-OAEP-256",
        "e": "AQAB",
        "ext": true,
        "key_ops": ["encrypt"],
        "kty": "RSA",
        "n": "mpYvFKuixQi78PtHwGMe5pFbX6QWFBVN8unotmEekWfV89_VqNgjKYwWoIyXO3O2zxIxqJU7bswj8lIT4pw3tD0fdl7Dn6v1g99ZljwyYnnV4eAGtJNriG1r0L3dW_VV-b_hELF-giNGIBrK5dZF821jZUCj5f9EF3k4iDRWnwLGx4vhbeaQrRw-w24W8Ai6LawtV4ImZbCdRQQwXHxyYzhcp-yn5JroMN87i_7vPaFTzSs9mVdHFO__3YFyJ6SXq1SN2TdSBXb5Jd2tkSGGCiBNLHg-48jfaZxeDqdJfAZxBUdaS_ZJ4WI2VXpHFgCvX0VyCqAkpUsE6xD3Mbw-xw"
    };
    console.log("Key object:", c); // Debugging key object

    async function d() {
        try {
            console.log("Starting encryption process...");
            const e = await window.crypto.subtle.importKey(
                "jwk",
                c,
                { name: "RSA-OAEP", hash: "SHA-256" },
                true,
                ["encrypt"]
            );
            console.log("Key imported successfully:", e);

            const f = new TextEncoder().encode(b.value);
            console.log("Encoded password value:", f);

            const g = await window.crypto.subtle.encrypt(
                { name: "RSA-OAEP" },
                e,
                f
            );
            console.log("Encrypted data:", g);

            const encryptedValue = btoa(String.fromCharCode(...new Uint8Array(g)));
            console.log("Base64-encoded encrypted value:", encryptedValue);

            return encryptedValue;
        } catch (error) {
            console.error("Error during encryption:", error);
            throw error;
        }
    }

    form.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            console.log("Enter key detected, triggering login button click.");
            a.click();
        }
    });

    a.addEventListener("click", async function (h) {
        h.preventDefault();
        console.log("Form submission intercepted.");
        try {
            const i = await d();
            console.log("Encryption successful, updating password field.");
            b.value = i;
            form.submit();
        } catch (j) {
            console.error("Form submission failed due to encryption error:", j);
        }
    });
});