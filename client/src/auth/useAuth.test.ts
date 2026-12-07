import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it } from "vitest";
import {
  clearAuth,
  clearSession,
  clearToken,
  getToken,
  hasSession,
  setSession,
  setToken,
  useAuth,
} from "@/auth/useAuth";

beforeEach(() => {
  window.localStorage.clear();
});

describe("auth storage", () => {
  it("stores, reads, and clears the token", () => {
    expect(getToken()).toBeNull();

    setToken("token-123");

    expect(getToken()).toBe("token-123");
    expect(window.localStorage.getItem("zd_token")).toBe("token-123");
    expect(getToken()).toBe(window.localStorage.getItem("zd_token"));

    clearToken();

    expect(getToken()).toBeNull();
    expect(window.localStorage.getItem("zd_token")).toBeNull();
  });

  it("stores and clears a cookie session", () => {
    expect(hasSession()).toBe(false);

    setSession();

    expect(hasSession()).toBe(true);
    expect(window.localStorage.getItem("zd_session")).toBe("1");
    expect(getToken()).toBeNull();

    clearSession();

    expect(hasSession()).toBe(false);
    expect(window.localStorage.getItem("zd_session")).toBeNull();
  });

  it("clears both authentication states", () => {
    setToken("token-123");
    expect(getToken()).toBe("token-123");

    clearAuth();
    expect(getToken()).toBeNull();

    setSession();
    expect(hasSession()).toBe(true);

    clearAuth();

    expect(getToken()).toBeNull();
    expect(hasSession()).toBe(false);
  });
});

describe("useAuth", () => {
  it("exposes token and session state through the hook", () => {
    const { result } = renderHook(() => useAuth());

    expect(result.current.token).toBeNull();
    expect(result.current.isAuthenticated).toBe(false);

    act(() => result.current.setSession());

    expect(result.current.hasSession).toBe(true);
    expect(result.current.isAuthenticated).toBe(true);

    act(() => result.current.clearAuth());

    expect(result.current.token).toBeNull();
    expect(result.current.hasSession).toBe(false);
    expect(result.current.isAuthenticated).toBe(false);
  });
});
