import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { register } from "@/api/auth";
import { LoginPage } from "@/features/auth/LoginPage";
import { RegisterPage } from "@/features/auth/RegisterPage";

vi.mock("@/api/auth", () => ({
  login: vi.fn(),
  register: vi.fn(),
}));

const registerMock = vi.mocked(register);

function renderRegisterPage() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/register"]}>
        <Routes>
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/login" element={<LoginPage />} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  window.localStorage.clear();
  registerMock.mockReset();
});

describe("RegisterPage", () => {
  it("creates an account and navigates to login", async () => {
    registerMock.mockResolvedValue(undefined);
    const user = userEvent.setup();
    renderRegisterPage();

    await user.type(screen.getByLabelText("Email"), "alice@example.com");
    await user.type(screen.getByLabelText("Password"), "Secret1!");
    await user.type(screen.getByLabelText("Confirm password"), "Secret1!");
    await user.click(screen.getByRole("button", { name: "Create account" }));

    expect(registerMock).toHaveBeenCalledWith({
      email: "alice@example.com",
      password: "Secret1!",
    });
    expect(
      await screen.findByText(
        "Account created successfully. Sign in to continue.",
      ),
    ).toBeInTheDocument();
    expect(
      screen.getByText("Enter the email and password for your account."),
    ).toBeInTheDocument();
  });

  it("shows a validation error when passwords do not match", async () => {
    const user = userEvent.setup();
    renderRegisterPage();

    await user.type(screen.getByLabelText("Email"), "alice@example.com");
    await user.type(screen.getByLabelText("Password"), "Secret1!");
    await user.type(screen.getByLabelText("Confirm password"), "Secret2!");
    await user.click(screen.getByRole("button", { name: "Create account" }));

    expect(await screen.findByText("Passwords do not match")).toBeInTheDocument();
    expect(registerMock).not.toHaveBeenCalled();
  });
});
