import json
import re
from typing import Optional


class AjaxResponseParser:
    """Handles extraction of HTML from FIA's Drupal AJAX responses."""

    @staticmethod
    def extract_html_from_ajax(response_text: str) -> Optional[str]:
        """Extract HTML fragment from Drupal AJAX JSON response or regex fallback."""
        html_fragment = AjaxResponseParser._extract_from_json(response_text)
        
        if not html_fragment:
            html_fragment = AjaxResponseParser._extract_via_regex(response_text)
        
        return html_fragment

    @staticmethod
    def _extract_from_json(response_text: str) -> Optional[str]:
        """Try to parse response as JSON and find HTML fragment in Drupal commands."""
        try:
            ajax_response = json.loads(response_text)
            
            if not isinstance(ajax_response, list):
                return None
            
            for command in ajax_response:
                if not isinstance(command, dict):
                    continue
                
                if AjaxResponseParser._is_insert_command(command):
                    html = AjaxResponseParser._extract_html_from_command(command)
                    if html:
                        return html
        except (json.JSONDecodeError, Exception):
            pass
        
        return None

    @staticmethod
    def _is_insert_command(command: dict) -> bool:
        """Check if command is a Drupal insert command."""
        return command.get('command') == 'insert'

    @staticmethod
    def _extract_html_from_command(command: dict) -> Optional[str]:
        """Extract HTML content from a Drupal command object."""
        data = command.get('data')
        if isinstance(data, str) and '<ul' in data:
            return data
        
        for value in command.values():
            if isinstance(value, str) and ('<ul' in value or '<div' in value) and 'document-row' in value:
                return value
        
        return None

    @staticmethod
    def _extract_via_regex(response_text: str) -> Optional[str]:
        """Fallback: extract HTML using regex pattern."""
        # Regex pattern: capture <ul> with class containing "document-row-wrapper" and all content until closing </ul>
        match = re.search(r'(?s)(<ul[^>]*document-row-wrapper[^>]*>.*?</ul>)', response_text)
        return match.group(1) if match else None
