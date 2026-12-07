import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { login } from "@/api/auth";
import { ApiError } from "@/api/client";
import { LoginPage } from "@/features/auth/LoginPage";

vi.mock("@/api/auth", () => ({
  login: vi.fn(),
  logout: vi.fn(),
  register: vi.fn(),
}));

const loginMock = vi.mocked(login);

function renderLoginPage() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/login"]}>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<div>Register page</div>} />
          <Route path="/" element={<div>Home page</div>} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  window.localStorage.clear();
  loginMock.mockReset();
});

describe("LoginPage", () => {
  it("submits credentials and navigates to the main page", async () => {
    loginMock.mockResolvedValue(undefined);
    const user = userEvent.setup();
    renderLoginPage();

    await user.type(screen.getByLabelText("Email"), "alice@example.com");
    await user.type(screen.getByLabelText("Password"), "secret");
    await user.click(screen.getByRole("button", { name: "Sign in" }));

    expect(loginMock.mock.calls[0][0]).toEqual({
      email: "alice@example.com",
      password: "secret",
    });
    expect(await screen.findByText("Home page")).toBeInTheDocument();
    expect(window.localStorage.getItem("zd_session")).toBe("1");
    expect(window.localStorage.getItem("zd_token")).toBeNull();
  });

  it("shows an invalid credentials message on 401", async () => {
    loginMock.mockRejectedValue(
      new ApiError("Invalid email or password", 401),
    );
    const user = userEvent.setup();
    renderLoginPage();

    await user.type(screen.getByLabelText("Email"), "alice@example.com");
    await user.type(screen.getByLabelText("Password"), "wrong");
    await user.click(screen.getByRole("button", { name: "Sign in" }));

    expect(await screen.findByRole("alert")).toHaveTextContent(
      "Invalid email or password",
    );
  });
});
