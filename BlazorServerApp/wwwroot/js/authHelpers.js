console.log("authHelpers.js загружен");

window.authHelpers = {
  triggerCookieRefresh: async function (userId) {
    console.log("triggerCookieRefresh работает");
    await fetch("/api/auth/refresh-cookie", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(userId),
    });
  },

  triggerLogout: async function () {
    console.log("triggerLogout работает");

    await fetch("/api/auth/logout", {
      method: "POST",
    });
  },

  triggerLogin: async function (userId) {
    await fetch("/api/auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(userId),
    });
  },
};
