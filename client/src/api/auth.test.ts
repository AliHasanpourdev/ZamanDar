import { beforeEach, describe, expect, it, vi } from "vitest";
import { request } from "@/api/client";
import { login, logout, register } from "@/api/auth";

vi.mock("@/api/client", () => ({
  request: vi.fn(),
}));

const requestMock = vi.mocked(request);

beforeEach(() => {
  requestMock.mockReset();
});

describe("login", () => {
  it("posts credentials and requests the session cookie", async () => {
    requestMock.mockResolvedValue(undefined);

    await login({
      email: "alice@example.com",
      password: "secret",
    });

    expect(requestMock).toHaveBeenCalledWith(
      "/api/Users/login?useCookies=true&useSessionCookies=true",
      {
        method: "POST",
        body: JSON.stringify({
          email: "alice@example.com",
          password: "secret",
        }),
      },
    );
  });
});

describe("logout", () => {
  it("posts to the logout endpoint", async () => {
    requestMock.mockResolvedValue(undefined);

    await logout();

    expect(requestMock).toHaveBeenCalledWith("/api/Users/logout", {
      method: "POST",
      body: JSON.stringify({}),
    });
  });
});

describe("register", () => {
  it("posts the new account to the identity endpoint", async () => {
    requestMock.mockResolvedValue(undefined);

    await register({ email: "alice@example.com", password: "Secret1!" });

    expect(requestMock).toHaveBeenCalledWith("/api/Users/register", {
      method: "POST",
      body: JSON.stringify({
        email: "alice@example.com",
        password: "Secret1!",
      }),
    });
  });
});
