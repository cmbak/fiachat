import { createRef } from "react";
import { describe, it, expect, vi } from "vitest";
import { fireEvent, render, screen } from "@testing-library/react";
import SignInModal from "./SignInModal";

describe("SignInModal", () => {
  it("calls onClose when the close button is clicked", () => {
    // Arrange
    const onClose = vi.fn();
    const ref = createRef<HTMLDialogElement>();

    render(<SignInModal ref={ref} onClose={onClose} />);
    ref.current?.showModal();

    // Act
    fireEvent.click(screen.getByRole("button", { name: "Close" }));

    // Assert
    expect(onClose).toHaveBeenCalledTimes(1);
  });
});
