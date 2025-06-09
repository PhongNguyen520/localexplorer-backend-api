window.addEventListener('load', () => {
    const originalFetch = window.fetch;

    window.fetch = async (...args) => {
        const [url, options] = args;

        const response = await originalFetch(...args);

        // Kiểm tra nếu gọi đến /authen/login và trả về token
        if (url.includes("/authen/login") && response.ok) {
            const clone = response.clone();
            const json = await clone.json();
            const token = json?.data?.accessToken;

            if (token) {
                localStorage.setItem('jwtToken', token);
                window.ui.preauthorizeApiKey('Bearer', 'Bearer ' + token);
                console.log("Bearer token đã tự động gán!");
            }
        }

        return response;
    };
});
