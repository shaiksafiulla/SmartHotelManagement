import { Navigate, Outlet } from "react-router";

function ProtectedRoute() {
    const accessToken = localStorage.getItem("accessToken");
    const accessExpiration = localStorage.getItem(
        "accessTokenExpiration"
    );

    const refreshToken = localStorage.getItem("refreshToken");
    const refreshExpiration = localStorage.getItem(
        "refreshTokenExpiration"
    );

    if (
        !accessToken ||
        !accessExpiration ||
        !refreshToken ||
        !refreshExpiration
    ) {
        return <Navigate to="/login" replace />;
    }

    const isAccessTokenExpired =
        new Date(accessExpiration).getTime() <= Date.now();

    const isRefreshTokenExpired =
        new Date(refreshExpiration).getTime() <= Date.now();

    if (isAccessTokenExpired && isRefreshTokenExpired) {
        localStorage.removeItem("accessToken");
        localStorage.removeItem("refreshToken");
        localStorage.removeItem("accessTokenExpiration");
        localStorage.removeItem("refreshTokenExpiration");

        return <Navigate to="/login" replace />;
    }

    if (isAccessTokenExpired) {
        // Refresh handling will be triggered by the API client.
        return <Outlet />;
    }

    return <Outlet />;
}

export default ProtectedRoute;