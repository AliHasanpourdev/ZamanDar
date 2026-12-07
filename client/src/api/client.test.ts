import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { getToken, hasSession, setSession, setToken } from "@/auth/useAuth";
import { ApiError, request } from "@/api/client";

const fetchMock = vi.fn();

beforeEach(() => {
  window.localStorage.clear();
  window.history.replaceState(null, "", "/");
  fetchMock.mockReset();
  vi.stubGlobal("fetch", fetchMock);
});

afterEach(() => {
  vi.unstubAllGlobals();
  window.localStorage.clear();
  window.history.replaceState(null, "", "/");
});

describe("request", () => {
  it("sends cookies with requests", async () => {
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ ok: true }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      }),
    );

    await request("/api/groups");

    const init = fetchMock.mock.calls[0][1] as RequestInit;
    expect(init.credentials).toBe("include");
  });

  it("adds the bearer token from localStorage", async () => {
    setToken("token-123");
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ ok: true }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      }),
    );

    await request("/api/groups");

    expect(fetchMock).toHaveBeenCalledTimes(1);
    const init = fetchMock.mock.calls[0][1] as RequestInit;
    const headers = new Headers(init.headers);
    expect(headers.get("Authorization")).toBe("Bearer token-123");
  });

  it("parses a JSON response", async () => {
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ groups: [{ id: "g1" }] }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      }),
    );

    const result = await request<{ groups: { id: string }[] }>("/api/groups");

    expect(result).toEqual({ groups: [{ id: "g1" }] });
  });

  it("clears auth, redirects, and throws on 401", async () => {
    setToken("expired");
    setSession();
    fetchMock.mockResolvedValue(new Response(null, { status: 401 }));

    const result = request("/api/groups");

    await expect(result).rejects.toBeInstanceOf(ApiError);
    await expect(result).rejects.toMatchObject({ status: 401 });
    expect(getToken()).toBeNull();
    expect(hasSession()).toBe(false);
    expect(window.location.pathname).toBe("/login");
  });
});
