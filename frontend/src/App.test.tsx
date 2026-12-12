import { describe, it, expect, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import App from "./App";

vi.mock("./context/AuthContext", () => ({
  useAuth: vi.fn(),
}));

describe("App", () => {
  it("renders the navbar and landing content on the root route", () => {
    // Act
    render(
      <MemoryRouter initialEntries={["/"]}>
        <App />
      </MemoryRouter>,
    );

    // Assert
    expect(screen.getByText("FIA Chat")).toBeInTheDocument();
    expect(
      screen.getByText(
        "Lorem ipsum dolor sit amet consectetur adipisicing elit",
      ),
    ).toBeInTheDocument();
  });

  it("renders the navbar and chat input", () => {
    // Act
    render(
      <MemoryRouter>
        <App />
      </MemoryRouter>,
    );

    // Assert
    expect(screen.getByText("Formula Chat")).toBeInTheDocument();
    expect(
      screen.getByPlaceholderText("Why were so many people speeding in Monaco"),
    ).toBeInTheDocument();
  });
});
