import React from "react";
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import App from "./App";
import api from "./api";

jest.mock("./api", () => ({ __esModule: true, default: { post: jest.fn(), get: jest.fn() } }));

describe("Meridian authentication and role interface", () => {
  beforeEach(() => { localStorage.clear(); jest.clearAllMocks(); });

  test("shows the sign-in screen and allows switching to registration", () => {
    render(<App />);
    expect(screen.getByRole("heading", { name: /sign in to meridian/i })).toBeInTheDocument();
    fireEvent.click(screen.getByRole("button", { name: /create account/i }));
    expect(screen.getByRole("heading", { name: /create your account/i })).toBeInTheDocument();
    expect(screen.getByLabelText(/full name/i)).toBeInTheDocument();
  });

  test("shows teacher workspace and record controls after successful login", async () => {
    api.post.mockResolvedValueOnce({ data: { userId: 7, name: "Taylor Reed", email: "taylor@example.com", designation: "Teacher", token: "test-token" } });
    api.get.mockResolvedValueOnce({ data: [] });
    render(<App />);
    fireEvent.change(screen.getByLabelText(/email address/i), { target: { value: "taylor@example.com" } });
    fireEvent.change(screen.getByLabelText(/password/i), { target: { value: "password123" } });
    fireEvent.click(screen.getByRole("button", { name: /sign in to workspace/i }));
    await waitFor(() => expect(screen.getByRole("heading", { name: /good to see you, taylor/i })).toBeInTheDocument());
    expect(screen.getByRole("button", { name: /add record/i })).toBeInTheDocument();
    expect(localStorage.getItem("sr_token")).toBe("test-token");
  });
});