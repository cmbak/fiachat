from beanie import Document
from models.pdf_info_status import PdfInfoStatus

class PdfInfo(Document):
  url: str
  title: str
  publish_date: str
  status: PdfInfoStatus

  class Settings:
    name = 'pdf_info'