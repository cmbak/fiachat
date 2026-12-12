import { describe, it, expect } from "vitest";
import { fireEvent, render, screen } from "@testing-library/react";
import Home from "./Home";

function getSignInDialog(): HTMLDialogElement {
  return screen.getByRole("dialog", { hidden: true }) as HTMLDialogElement;
}

function clickButton(name: string): void {
  fireEvent.click(screen.getByRole("button", { name }));
}

describe("Home sign in modal", () => {
  it("keeps the sign in modal closed on load", () => {
    // Arrange
    render(<Home />);

    // Act
    const dialog = getSignInDialog();

    // Assert
    expect(dialog).not.toHaveAttribute("open");
  });

  // TODO: for 'Ask' button, this should only happen if they're not logged in
  it.each(["Sign in", "Ask"])(
    "opens the sign in modal when the %s button is clicked",
    (name) => {
      // Arrange
      render(<Home />);

      // Act
      clickButton(name);

      // Assert
      expect(getSignInDialog()).toHaveAttribute("open");
    },
  );

  it("closes the sign in modal when its close button is clicked", () => {
    // Arrange
    render(<Home />);
    clickButton("Sign in");

    // Act
    clickButton("Close");

    // Assert
    expect(getSignInDialog()).not.toHaveAttribute("open");
  });
});
